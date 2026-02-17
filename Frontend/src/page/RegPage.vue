<template>
  <div class="registration-page">
    <div class="registration-card">
      <div class="header">
        <h1>Регистрация</h1>
      </div>

      <!-- STEP 0: Email и код -->
      <div v-if="currentStep === 0" class="step-content">
        <div class="form-group">
          <div class="input-row">
            <label>Почта</label>
            <div class="email-input-wrapper">
              <input v-model="emailInput" class="form-input" :disabled="isSendingCode || isVerifyingCode || currentStep > 0"/>
              <select  v-model="selectedDomain" class="email-domain-select" :disabled="isSendingCode || isVerifyingCode || currentStep > 0">                <option v-for="d in emailDomains" :key="d" :value="d">@{{ d }}</option>
              </select>
            </div>
          </div>
          <div class="input-row">
            <label>Код подтверждения</label>
            <div class="code-input-wrapper">
              <input v-model="codeInput" class="form-input" maxlength="6" inputmode="numeric" pattern="[0-9]*"
               placeholder="123456" :disabled="isSendingCode || isVerifyingCode" @input="codeInput = codeInput.replace(/\D/g, '')"/>
              <button class="request-code-btn" @click="sendCode"
                :disabled="!emailInput || codeCooldown > 0 || isSendingCode">
                <span v-if="codeCooldown">{{ codeCooldown }}с</span>
                <span v-else-if="isSendingCode">Отправка...</span>
                <span v-else>Запросить код</span>
              </button>
            </div>
            <div class="hint-text">Код действителен 1 минуту</div>
          </div>
        </div>

        <div class="buttons-row">
          <button class="btn btn-next" @click="verifyCodeAndContinue"
            :disabled="codeInput.length !== 6 || isVerifyingCode">
            <span v-if="isVerifyingCode">Проверка...</span>
            <span v-else>Далее</span>
          </button>
        </div>

        <div v-if="step1Message" class="result-message" :class="{ error: step1Error, success: !step1Error }">
          {{ step1Message }}
        </div>
      </div>

      <!-- STEP 1: Логин и пароль -->
      <div v-if="currentStep === 1" class="step-content">
        <div class="form-group">
          <div class="input-row">
            <label>Логин</label>
            <input v-model="user.login" class="form-input" @blur="validateLogin" />
            <div v-if="loginError" class="error-text">{{ loginError }}</div>
          </div>

          <div class="input-row">
            <label>Пароль</label>
            <input v-model="user.password" type="password" class="form-input" @input="validatePasswords" />
            <div v-if="passwordError" class="error-text">{{ passwordError }}</div>
          </div>

          <div class="input-row">
            <label>Подтверждение пароля</label>
            <input v-model="confirmPassword" type="password" class="form-input" @input="validatePasswords" />
          </div>
        </div>

        <div class="buttons-row">
          <button class="btn btn-back" @click="goBackToStep0">Назад</button>
          <button class="btn btn-next" @click="currentStep = 2" :disabled="!isStep2Valid">Далее</button>
        </div>
      </div>

      <!-- STEP 2: Доп. данные и завершение -->
      <div v-if="currentStep === 2" class="step-content">
        <div class="form-group">
          <div class="input-row">
            <label>Описание</label>
            <textarea v-model="user.description" class="form-textarea" />
          </div>

          <div class="input-row">
            <label>Тэг</label>
            <input v-model="user.tagUser" class="form-input" @blur="validateTag" />
            <div v-if="tagError" class="error-text">{{ tagError }}</div>
          </div>

          <div class="input-row">
            <label>Фото</label>
            <div class="photo-upload-area">
              <div class="photo-placeholder" @click="triggerFileInput">
                <span v-if="!user.photo" class="photo-text">+</span>
                <img v-else :src="user.photo" class="uploaded-photo" />
              </div>
              <input ref="fileInput" type="file" hidden @change="handlePhotoUpload" />
            </div>
          </div>
        </div>

        <div class="buttons-row">
          <button class="btn btn-back" @click="currentStep = 1">Назад</button>
          <button class="btn btn-login" @click="completeRegistration" :disabled="isRegistering">
            <span v-if="isRegistering">Регистрация...</span>
            <span v-else>Завершить</span>
          </button>
        </div>

        <div v-if="step3Message" class="result-message" :class="{ error: step3Error, success: !step3Error }">
          {{ step3Message }}
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import { UserController } from '../controllers/UserController'

const router = useRouter()
const ws = new UserController()

// ---------------------- STATE ----------------------
const emailInput = ref('')
const selectedDomain = ref('mail.ru')
const emailDomains = ['mail.ru', 'gmail.com', 'yandex.ru']
const codeInput = ref('')
const codeCooldown = ref(0)
let cooldownTimer = null

const currentStep = ref(0)
const isSendingCode = ref(false)
const isVerifyingCode = ref(false)
const isRegistering = ref(false)

const step1Message = ref('')
const step1Error = ref(false)
const step3Message = ref('')
const step3Error = ref(false)

const user = ref({
  login: '',
  password: '',
  email: '',
  description: '',
  tagUser: '',
  photo: null
})
const confirmPassword = ref('')
const loginError = ref('')
const passwordError = ref('')
const tagError = ref('')

const fullEmail = computed(() => `${emailInput.value}@${selectedDomain.value}`)
const isStep2Valid = computed(() =>
  user.value.login &&
  user.value.password &&
  confirmPassword.value === user.value.password &&
  !loginError.value &&
  !passwordError.value
)

// ---------------------- LIFECYCLE ----------------------
const handleBeforeUnload = () => {
  if (user.value.email && currentStep.value < 2) {
    ws.deleteUserCodeSync(user.value.email)
  }
}

onMounted(async () => {
  await ws.connect()
  window.addEventListener('beforeunload', handleBeforeUnload)
})

onUnmounted(() => {
  clearInterval(cooldownTimer)
  if (user.value.email && currentStep.value < 2) ws.deleteUserCode(user.value.email, () => {})
  window.removeEventListener('beforeunload', handleBeforeUnload)
  ws.disconnect()
})

// ---------------------- STEP 0: EMAIL & CODE ----------------------
const sendCode = () => {
  if (!fullEmail.value) return
  isSendingCode.value = true
  codeInput.value = ''
  user.value.email = fullEmail.value // фиксируем email на момент отправки
  step1Message.value = ''
  
  ws.sendCodeToEmail(user.value.email, res => {
    isSendingCode.value = false
    if (res.success) {
      step1Message.value = 'Код отправлен'
      step1Error.value = false
      startCooldown()
    } else {
      step1Message.value = res.error || 'Ошибка отправки кода'
      step1Error.value = true
    }
  })
}

const goBackToStep0 = () => {
  currentStep.value = 0
  codeInput.value = ''
  step1Message.value = ''
  step1Error.value = false
}
const verifyCodeAndContinue = () => {
  if (!fullEmail.value) return
  user.value.email = fullEmail.value
  isVerifyingCode.value = true

 ws.verifyCode(codeInput.value, user.value.email, res => {
  isVerifyingCode.value = false
  if (res.success) {
    currentStep.value = 1
  } else {
    step1Message.value = res.error || 'Неверный код'
    step1Error.value = true
  }
})
}

// ---------------------- COOLDOWN TIMER ----------------------
const startCooldown = () => {
  codeCooldown.value = 60
  cooldownTimer = setInterval(() => {
    if (--codeCooldown.value <= 0) clearInterval(cooldownTimer)
  }, 1000)
}

// ---------------------- VALIDATIONS ----------------------
const validateLogin = () => {
  loginError.value =
    !user.value.login ? 'Введите логин' :
    user.value.login.length < 3 ? 'Минимум 3 символа' : ''
}

const validatePasswords = () => {
  passwordError.value =
    !user.value.password ? 'Введите пароль' :
    user.value.password.length < 6 ? 'Минимум 6 символов' :
    confirmPassword.value && user.value.password !== confirmPassword.value ? 'Пароли не совпадают' : ''
}

const validateTag = () => {
  if (!user.value.tagUser) return
  if (!user.value.tagUser.startsWith('@')) user.value.tagUser = '@' + user.value.tagUser
  const tagWithoutAt = user.value.tagUser.slice(1)
  if (tagWithoutAt.length > 20) tagError.value = 'Тег не более 20 символов'
  else if (!/^[a-zA-Z0-9_]+$/.test(tagWithoutAt)) tagError.value = 'Разрешены только буквы, цифры и _'
  else tagError.value = ''
}

// ---------------------- PHOTO UPLOAD ----------------------
const fileInput = ref(null)
const triggerFileInput = () => fileInput.value.click()
const handlePhotoUpload = e => {
  const file = e.target.files[0]
  if (!file || !file.type.startsWith('image/')) return
  const reader = new FileReader()
  reader.onload = ev => user.value.photo = ev.target.result
  reader.readAsDataURL(file)
}

// ---------------------- COMPLETE REGISTRATION ----------------------
const completeRegistration = () => {
  isRegistering.value = true

  ws.registerUser(
    {
      email: user.value.email,
      login: user.value.login,
      password: user.value.password,
      description: user.value.description,
      tagUser: user.value.tagUser
    },
    res => {
      isRegistering.value = false
      if (res.success) router.push('/auth')
      else {
        step3Message.value = res.message || 'Ошибка регистрации'
        step3Error.value = true
      }
    }
  )
}
</script>
<style scoped>
/* Стили остаются такими же, как в вашем примере */
.registration-page {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #CAFCCA;
  padding: 20px;
}

.registration-card {
  background: white;
  border-radius: 12px;
  padding: 40px;
  width: 100%;
  max-width: 450px;
  box-shadow: 0 5px 20px rgba(0, 126, 0, 0.1);
  border: 1px solid rgba(0, 126, 0, 0.1);
}

.header {
  text-align: center;
  margin-bottom: 30px;
}

.header h1 {
  color: #007E00;
  font-size: 28px;
  font-weight: 600;
  margin: 0;
}

.step-content {
  animation: fadeIn 0.3s ease;
}

@keyframes fadeIn {
  from {
    opacity: 0;
    transform: translateY(10px);
  }

  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.form-group {
  margin-bottom: 30px;
}

.input-row {
  margin-bottom: 20px;
}

.input-row:last-child {
  margin-bottom: 0;
}

.input-row label {
  display: block;
  margin-bottom: 8px;
  color: #007E00;
  font-size: 16px;
  font-weight: 500;
}

.form-input,
.form-textarea {
  width: 100%;
  padding: 14px 16px;
  border: 2px solid #94DA94;
  border-radius: 8px;
  font-size: 16px;
  transition: border-color 0.3s;
  box-sizing: border-box;
  color: #333;
  font-family: inherit;
}

.form-input:focus,
.form-textarea:focus {
  outline: none;
  border-color: #41A641;
  box-shadow: 0 0 0 3px rgba(65, 166, 65, 0.1);
}

.form-input:disabled,
.form-textarea:disabled {
  background: #f5f5f5;
  cursor: not-allowed;
  opacity: 0.7;
}

.email-input-wrapper {
  display: flex;
  align-items: center;
}

.email-input-wrapper .form-input {
  border-radius: 8px 0 0 8px;
  border-right: none;
}

.email-domain-select {
  padding: 14px 16px;
  background: #94DA94;
  border: 2px solid #94DA94;
  border-left: none;
  border-radius: 0 8px 8px 0;
  color: white;
  font-size: 16px;
  min-width: 120px;
  text-align: center;
  font-weight: 500;
  cursor: pointer;
}

.email-domain-select:disabled {
  opacity: 0.7;
  cursor: not-allowed;
}

.code-input-wrapper {
  display: flex;
  gap: 10px;
}

.code-input-wrapper .form-input {
  flex: 1;
}

.request-code-btn {
  padding: 14px 20px;
  background: #41A641;
  color: white;
  border: none;
  border-radius: 8px;
  font-size: 16px;
  font-weight: 500;
  cursor: pointer;
  min-width: 140px;
  transition: all 0.3s;
  white-space: nowrap;
}

.request-code-btn:hover:not(:disabled) {
  background: #389038;
  transform: translateY(-1px);
}

.request-code-btn:disabled {
  background: #94DA94;
  cursor: not-allowed;
  transform: none;
}

.hint-text {
  font-size: 12px;
  color: #666;
  margin-top: 5px;
  text-align: center;
}

.password-input-wrapper {
  position: relative;
}

.password-toggle {
  position: absolute;
  right: 12px;
  top: 50%;
  transform: translateY(-50%);
  background: none;
  border: none;
  cursor: pointer;
  font-size: 20px;
  padding: 5px;
  color: #007E00;
}

.error-text {
  color: #ff6b6b;
  font-size: 14px;
  margin-top: 5px;
}

.form-textarea {
  resize: vertical;
  min-height: 100px;
}

.buttons-row {
  display: flex;
  justify-content: space-between;
  margin-top: 30px;
  gap: 15px;
}

.btn {
  padding: 14px 30px;
  font-size: 16px;
  font-weight: 500;
  border: none;
  border-radius: 8px;
  cursor: pointer;
  transition: all 0.3s;
  flex: 1;
}

.btn-back {
  background: #94DA94;
  color: white;
}

.btn-back:hover:not(:disabled) {
  background: #83C783;
  transform: translateY(-1px);
}

.btn-back:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.btn-next {
  background: #41A641;
  color: white;
}

.btn-next:hover:not(:disabled) {
  background: #389038;
  transform: translateY(-1px);
}

.btn-next:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.btn-login {
  background: #007E00;
  color: white;
}

.btn-login:hover:not(:disabled) {
  background: #006900;
  transform: translateY(-1px);
}

.btn-login:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.photo-upload-area {
  text-align: center;
}

.photo-placeholder {
  width: 120px;
  height: 120px;
  margin: 0 auto 15px;
  background: #f0f0f0;
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  border: 2px dashed #94DA94;
  cursor: pointer;
  transition: all 0.3s;
  overflow: hidden;
}

.photo-placeholder:hover:not(.disabled) {
  border-color: #41A641;
  background: #F0F8F0;
}

.photo-text {
  font-size: 36px;
  font-weight: bold;
  color: #94DA94;
}

.uploaded-photo {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.photo-actions {
  display: flex;
  gap: 10px;
  justify-content: center;
}

.btn-change-photo {
  padding: 8px 16px;
  background: #41A641;
  color: white;
  border: none;
  border-radius: 6px;
  cursor: pointer;
  font-size: 14px;
  transition: background 0.3s;
}

.btn-change-photo:hover:not(:disabled) {
  background: #389038;
}

.btn-change-photo:disabled {
  opacity: 0.7;
  cursor: not-allowed;
}

.btn-remove-photo {
  padding: 8px 16px;
  background: #ff6b6b;
  color: white;
  border: none;
  border-radius: 6px;
  cursor: pointer;
  font-size: 14px;
  transition: background 0.3s;
}

.btn-remove-photo:hover:not(:disabled) {
  background: #ff5252;
}

.btn-remove-photo:disabled {
  opacity: 0.7;
  cursor: not-allowed;
}

.result-message {
  margin-top: 20px;
  padding: 12px;
  border-radius: 8px;
  text-align: center;
  font-size: 14px;
  font-weight: 500;
  animation: fadeIn 0.3s ease;
}

.result-message.success {
  background: #e8f5e9;
  color: #2e7d32;
  border: 1px solid #c8e6c9;
}

.result-message.error {
  background: #ffebee;
  color: #c62828;
  border: 1px solid #ffcdd2;
}

@media (max-width: 500px) {
  .registration-card {
    padding: 25px 20px;
  }

  .btn {
    padding: 12px 20px;
    font-size: 15px;
  }

  .email-domain-select {
    padding: 14px 12px;
    min-width: 100px;
    font-size: 14px;
  }

  .request-code-btn {
    padding: 14px 12px;
    min-width: 110px;
    font-size: 14px;
  }
}
</style>