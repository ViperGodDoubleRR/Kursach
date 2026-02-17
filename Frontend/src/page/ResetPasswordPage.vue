<template>
  <div class="reset-page">
    <div class="reset-card">
      <div class="header">
        <h1>Сброс пароля</h1>
      </div>

      <div class="steps-numbers">
        <div v-for="n in 2" :key="n" class="step-number"
             :class="{ 'active': currentStep === n-1, 'completed': currentStep > n-1 }">
          {{ n }}
        </div>
      </div>

      <!-- Шаг 1: Email и код -->
      <div v-if="currentStep === 0" class="step-content">
        <div class="form-group">
          <div class="input-row">
            <label>Почта</label>
            <div class="email-input-wrapper">
              <input v-model="emailInput" type="text" class="form-input" placeholder="Login" :disabled="isLoading">
              <select v-model="selectedDomain" class="email-domain-select" :disabled="isLoading">
                <option v-for="domain in emailDomains" :key="domain" :value="domain">
                  @{{ domain }}
                </option>
              </select>
            </div>
          </div>

          <div class="input-row">
            <label>Код подтверждения</label>
            <div class="code-input-wrapper">
              <input v-model="codeInput" type="text" class="form-input"
                     placeholder="123456" maxlength="6" @input="formatCode" :disabled="isLoading">
              <button class="request-code-btn" @click="sendResetCode"
                      :disabled="!emailInput || codeCooldown > 0 || isLoading">
                <span v-if="codeCooldown > 0">{{ codeCooldown }}с</span>
                <span v-else>Запросить код</span>
              </button>
            </div>
            <div class="hint-text">Код действителен 1 минуту</div>
          </div>

          <div v-if="message" class="result-message" :class="{ error: isError, success: !isError }">
            {{ message }}
          </div>
        </div>

        <div class="buttons-row">
          <button class="btn btn-back" @click="goToAuth" :disabled="isLoading">Назад</button>
          <button class="btn btn-next" @click="verifyCodeAndContinue"
                  :disabled="!codeInput || codeInput.length !== 6 || isLoading || isVerifying">
            <span v-if="isVerifying">Проверка...</span>
            <span v-else>Далее</span>
          </button>
        </div>
      </div>

      <!-- Шаг 2: Новый пароль -->
      <div v-if="currentStep === 1" class="step-content">
        <div class="form-group">
          <div class="input-row">
            <label>Новый пароль</label>
            <div class="password-input-wrapper">
              <input v-model="newPassword" :type="showNewPassword ? 'text' : 'password'"
                     class="form-input" placeholder="Введите новый пароль" @input="validatePasswords" :disabled="isLoading">
              <button class="password-toggle" @click="showNewPassword = !showNewPassword" type="button">
                {{ showNewPassword ? '🙈' : '👁️' }}
              </button>
            </div>
            <div v-if="passwordError" class="error-text">{{ passwordError }}</div>
          </div>

          <div class="input-row">
            <label>Повтор пароля</label>
            <div class="password-input-wrapper">
              <input v-model="confirmPassword" :type="showConfirmPassword ? 'text' : 'password'"
                     class="form-input" placeholder="Повторите пароль" @input="validatePasswords" :disabled="isLoading">
              <button class="password-toggle" @click="showConfirmPassword = !showConfirmPassword" type="button">
                {{ showConfirmPassword ? '🙈' : '👁️' }}
              </button>
            </div>
          </div>

          <div v-if="resetMessage" class="result-message" :class="{ error: resetError, success: !resetError }">
            {{ resetMessage }}
          </div>
        </div>

        <div class="buttons-row">
          <button class="btn btn-back" @click="prevStep" :disabled="isLoading">Назад</button>
          <button class="btn btn-submit" @click="resetPassword" :disabled="!isFormValid || isLoading || isResetting">
            <span v-if="isResetting">Сброс...</span>
            <span v-else>Сбросить пароль</span>
          </button>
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
const userController = new UserController()

// --- состояние ---
const emailInput = ref('')
const selectedDomain = ref('mail.ru')
const emailDomains = ref(['mail.ru','gmail.com','yandex.ru','yahoo.com','outlook.com','hotmail.com','icloud.com'])
const codeInput = ref('')
const newPassword = ref('')
const confirmPassword = ref('')

const currentStep = ref(0)
const showNewPassword = ref(false)
const showConfirmPassword = ref(false)
const codeCooldown = ref(0)
const message = ref('')
const isError = ref(false)
const resetMessage = ref('')
const resetError = ref(false)
const passwordError = ref('')
const isLoading = ref(false)
const isVerifying = ref(false)
const isResetting = ref(false)
const codeVerified = ref(false)

const isFormValid = computed(() => {
  return newPassword.value && confirmPassword.value &&
         newPassword.value === confirmPassword.value &&
         newPassword.value.length >= 6 && !passwordError.value
})

let codeCooldownInterval = null
const startCodeCooldown = () => {
  codeCooldown.value = 60
  clearInterval(codeCooldownInterval)
  codeCooldownInterval = setInterval(() => {
    if (codeCooldown.value > 0) codeCooldown.value--
    else clearInterval(codeCooldownInterval)
  }, 1000)
}

const showMessage = (msg, error = false) => {
  message.value = msg
  isError.value = error
}

const formatCode = () => {
  codeInput.value = codeInput.value.replace(/\D/g, '').slice(0, 6)
}

const validatePasswords = () => {
  if (!newPassword.value) return passwordError.value = ''
  if (newPassword.value.length < 6) return passwordError.value = 'Пароль должен быть не менее 6 символов'
  if (confirmPassword.value && newPassword.value !== confirmPassword.value) return passwordError.value = 'Пароли не совпадают'
  passwordError.value = ''
}

// --- Методы ---
const sendResetCode = () => {
  if (!emailInput.value) return showMessage('❌ Введите логин', true)
  const fullEmail = `${emailInput.value}@${selectedDomain.value}`
  isLoading.value = true
  showMessage('🔄 Отправка кода...', false)

  userController.sendCodeToEmailResetPassword(fullEmail, (data) => {
    isLoading.value = false
    if (data.success) {
      showMessage('✅ Код отправлен', false)
      startCodeCooldown()
    } else {
      showMessage(`❌ ${data.error || 'Не удалось отправить код'}`, true)
    }
  })
}

const verifyCodeAndContinue = () => {
  if (!codeInput.value || codeInput.value.length !== 6) return showMessage('❌ Введите 6-значный код', true)
  const fullEmail = `${emailInput.value}@${selectedDomain.value}`
  isVerifying.value = true
  isLoading.value = true
  showMessage('🔄 Проверка кода...', false)

  userController.verifyCode(codeInput.value, fullEmail, (data) => {
    isVerifying.value = false
    isLoading.value = false
    if (data.success) {
      showMessage('✅ Код подтвержден', false)
      codeVerified.value = true
      currentStep.value = 1
    } else {
      showMessage('❌ Неверный код подтверждения', true)
    }
  })
}


const resetPassword = () => {
  validatePasswords()
  if (passwordError.value) { resetMessage.value = passwordError.value; resetError.value = true; return }
  if (!newPassword.value || !confirmPassword.value) { resetMessage.value = 'Заполните все поля'; resetError.value = true; return }
  if (newPassword.value !== confirmPassword.value) { resetMessage.value = 'Пароли не совпадают'; resetError.value = true; return }
  if (!codeVerified.value) { resetMessage.value = 'Код подтверждения не пройден'; resetError.value = true; return }

  isResetting.value = true
  isLoading.value = true
  resetMessage.value = '🔄 Сброс пароля...'
  resetError.value = false

  userController.sendResetPassword(newPassword.value, (data) => {
    isResetting.value = false
    isLoading.value = false
    if (data.success) {
      resetMessage.value = data.message || '✅ Пароль успешно изменен!'
      resetError.value = false
      setTimeout(() => router.push('/auth'), 2000)
    } else {
      resetMessage.value = data.error || '❌ Ошибка сброса пароля'
      resetError.value = true
    }
  })
}

const goToAuth = () => router.push('/auth')
const prevStep = () => { if (currentStep.value > 0) currentStep.value--; resetMessage.value=''; resetError.value=false }

// --- Подключение WebSocket ---
onMounted(async () => {
  await userController.connect()
})

onUnmounted(() => {
  clearInterval(codeCooldownInterval)
  userController.disconnect()
})
</script>



<style scoped>
.reset-page {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #CAFCCA;
  padding: 20px;
}

.reset-card {
  background: white;
  border-radius: 12px;
  padding: 40px;
  width: 100%;
  max-width: 500px;
  box-shadow: 0 5px 20px rgba(0, 126, 0, 0.1);
  border: 1px solid rgba(0, 126, 0, 0.1);
  position: relative;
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

.steps-numbers {
  display: flex;
  justify-content: center;
  gap: 100px;
  margin-bottom: 40px;
  position: relative;
}

.steps-numbers::before {
  content: '';
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translateX(-50%);
  height: 2px;
  background: rgba(0, 126, 0, 0.1);
  width: 80px;
  z-index: 0;
}

.step-number {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  background: rgba(0, 126, 0, 0.27);
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 18px;
  font-weight: 600;
  color: white;
  position: relative;
  z-index: 1;
  transition: all 0.3s ease;
}

.step-number.active {
  background: #007E00;
  transform: scale(1.1);
  box-shadow: 0 0 0 4px rgba(0, 126, 0, 0.2);
}

.step-number.completed {
  background: rgba(0, 126, 0, 0.68);
}

.step-content {
  animation: fadeIn 0.3s ease;
}

@keyframes fadeIn {
  from { opacity: 0; transform: translateY(10px); }
  to { opacity: 1; transform: translateY(0); }
}

.form-group {
  margin-bottom: 30px;
}

.input-row {
  margin-bottom: 25px;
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

.form-input {
  width: 100%;
  padding: 14px 16px;
  border: 2px solid #94DA94;
  border-radius: 8px;
  font-size: 16px;
  transition: border-color 0.3s;
  box-sizing: border-box;
  color: #333;
}

.form-input:focus {
  outline: none;
  border-color: #41A641;
  box-shadow: 0 0 0 3px rgba(65, 166, 65, 0.1);
}

.form-input:disabled {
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

.result-message {
  margin-top: 15px;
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

.buttons-row {
  display: flex;
  justify-content: space-between;
  margin-top: 40px;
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
  margin: 0 5px;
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

.btn-submit {
  background: #007E00;
  color: white;
}

.btn-submit:hover:not(:disabled) {
  background: #006900;
  transform: translateY(-1px);
}

.btn-submit:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

@media (max-width: 600px) {
  .reset-card {
    padding: 30px 20px;
  }
  
  .steps-numbers {
    gap: 60px;
  }
  
  .steps-numbers::before {
    width: 40px;
  }
  
  .step-number {
    width: 35px;
    height: 35px;
    font-size: 16px;
  }
  
  .btn {
    padding: 12px 15px;
    font-size: 14px;
  }
  
  .email-domain-select {
    padding: 14px 10px;
    min-width: 90px;
    font-size: 14px;
  }
  
  .request-code-btn {
    padding: 14px 10px;
    min-width: 110px;
    font-size: 14px;
  }
}
</style>