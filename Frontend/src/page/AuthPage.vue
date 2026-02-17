<template>
  <div class="auth-page">
    <div class="auth-card">
      <!-- Заголовок -->
      <div class="header">
        <h1>Вход</h1>
      </div>

      <form @submit.prevent="handleLogin" class="auth-form">
        <div class="input-row">
          <label>Почта</label>
          <div class="email-input-wrapper">
            <input
              v-model="emailInput"
              type="text"
              class="form-input"
              placeholder="Gogal23"
              required
              :disabled="isLoading"
            >
            <select 
              v-model="selectedDomain" 
              class="email-domain-select"
              :disabled="isLoading"
            >
              <option v-for="domain in emailDomains" :key="domain" :value="domain">
                @{{ domain }}
              </option>
            </select>
          </div>
        </div>

        <!-- Пароль -->
        <div class="input-row">
          <label>Пароль</label>
          <div class="password-input-wrapper">
            <input
              v-model="password"
              :type="showPassword ? 'text' : 'password'"
              class="form-input"
              placeholder="Введите пароль"
              required
              :disabled="isLoading"
            >
            <button
              type="button"
              class="password-toggle"
              @click="showPassword = !showPassword"
            >
              {{ showPassword ? '🙈' : '👁️' }}
            </button>
          </div>
        </div>

        <!-- Код подтверждения -->
        <div class="input-row">
          <label>Код подтверждения</label>
          <div class="code-input-wrapper">
            <input
              v-model="code"
              type="text"
              class="form-input"
              placeholder="123456"
              maxlength="6"
              @input="formatCode"
              required
              :disabled="isLoading"
            >
            <button
              type="button"
              class="request-code-btn"
              @click="sendAuthCode"
              :disabled="!emailInput || codeCooldown > 0 || isLoading"
            >
              <span v-if="codeCooldown > 0">{{ codeCooldown }}с</span>
              <span v-else>Запросить код</span>
            </button>
          </div>
          <div class="hint-text">
            Код действителен 1 минуту
          </div>
        </div>

        <div v-if="message" class="result-message" :class="{ error: isError, success: !isError }">
          {{ message }}
        </div>

        <button 
          type="submit" 
          class="btn-login-submit"
          :disabled="!isFormValid || isLoading"
        >
          <span v-if="isLoading">Вход...</span>
          <span v-else>Войти</span>
        </button>
      </form>

      <div class="auth-links">
        <router-link to="/reset-password" class="link">
          Забыли пароль?
        </router-link>
        <div class="register-link">
          <span>Нет аккаунта?</span>
          <router-link to="/reg" class="link">
            Зарегистрироваться
          </router-link>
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

const emailInput = ref('')
const selectedDomain = ref('mail.ru')
const emailDomains = ref(['mail.ru', 'gmail.com', 'yandex.ru', 'yahoo.com', 'outlook.com', 'hotmail.com', 'icloud.com'])
const password = ref('')
const code = ref('')

const showPassword = ref(false)
const codeCooldown = ref(0)
const message = ref('')
const isError = ref(false)
const isLoading = ref(false)

const isFormValid = computed(() => {
  return emailInput.value && password.value && code.value && code.value.length === 6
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

const formatCode = () => {
  code.value = code.value.replace(/\D/g, '').slice(0, 6)
}

const sendAuthCode = async () => {
  if (!emailInput.value) return showMessage('Введите email', true)
  const fullEmail = `${emailInput.value}@${selectedDomain.value}`
  isLoading.value = true
  try {
    userController.setCurrentEmail(fullEmail)
    await userController.sendCodeToEmailResetPassword(fullEmail, () => {})
    showMessage('Код отправлен на ваш email', false)
    startCodeCooldown()
  } catch (error) {
    showMessage(`Ошибка: ${error.message}`, true)
  } finally {
    isLoading.value = false
  }
}

const handleLogin = async () => {
  if (!isFormValid.value) return showMessage('Заполните все поля правильно', true)
  const fullEmail = `${emailInput.value}@${selectedDomain.value}`
  isLoading.value = true
  showMessage('Проверка данных...', false)
  try {
    await userController.login(fullEmail, password.value, code.value)
    showMessage('Вход успешен!', false)
    setTimeout(() => router.push('/'), 500)
  } catch (err) {
    showMessage(err.message, true)
  } finally {
    isLoading.value = false
  }
}

const showMessage = (msg, error = false) => {
  message.value = msg
  isError.value = error
}

onMounted(async () => {
  userController.onMessage((data) => console.log('WS message:', data))
  await userController.connect()
})

onUnmounted(() => clearInterval(codeCooldownInterval))
</script>

<style scoped>
  hint-text {
  font-size: 12px;
  color: #666;
  margin-top: 5px;
  text-align: center;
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

.btn-login-submit:disabled {
  opacity: 0.5;
  cursor: not-allowed;
  transform: none !important;
}
.auth-page {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #CAFCCA;
  padding: 20px;
}

.auth-card {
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

.auth-form {
  margin-bottom: 30px;
}

.input-row {
  margin-bottom: 25px;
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

.email-input-wrapper {
  display: flex;
  align-items: center;
}

.email-input-wrapper .form-input {
  border-radius: 8px 0 0 8px;
  border-right: none;
}

.email-domain {
  padding: 14px 20px;
  background: #94DA94;
  border: 2px solid #94DA94;
  border-left: none;
  border-radius: 0 8px 8px 0;
  color: white;
  font-size: 16px;
  min-width: 100px;
  text-align: center;
  font-weight: 500;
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

.code-input-wrapper {
  display: flex;
  gap: 10px;
}

.code-input-wrapper .form-input {
  flex: 1;
}

.request-code-btn {
  padding: 14px 24px;
  background: #41A641;
  color: white;
  border: none;
  border-radius: 8px;
  font-size: 16px;
  font-weight: 500;
  cursor: pointer;
  min-width: 120px;
  transition: all 0.3s;
}

.request-code-btn:hover:not(:disabled) {
  background: #389038;
  transform: translateY(-1px);
}

.request-code-btn:disabled {
  background: #94DA94;
  cursor: not-allowed;
}

.btn-login-submit {
  width: 100%;
  padding: 16px;
  background: #007E00;
  color: white;
  border: none;
  border-radius: 8px;
  font-size: 18px;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.3s;
  margin-top: 10px;
}

.btn-login-submit:hover {
  background: #006900;
  transform: translateY(-2px);
  box-shadow: 0 5px 15px rgba(0, 126, 0, 0.2);
}

.auth-links {
  text-align: center;
  margin-top: 30px;
  padding-top: 20px;
  border-top: 1px solid rgba(0, 126, 0, 0.1);
}

.link {
  color: #41A641;
  text-decoration: none;
  font-weight: 500;
  transition: color 0.3s;
}

.link:hover {
  color: #007E00;
  text-decoration: underline;
}

.register-link {
  margin-top: 15px;
  color: #666;
}

.register-link span {
  margin-right: 5px;
}

.loading-overlay {
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(255, 255, 255, 0.9);
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 12px;
}

.loading-spinner {
  width: 50px;
  height: 50px;
  border: 4px solid rgba(0, 126, 0, 0.1);
  border-top-color: #007E00;
  border-radius: 50%;
  animation: spin 1s linear infinite;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}

/* Адаптивность */
@media (max-width: 600px) {
  .auth-card {
    padding: 30px 20px;
  }
  
  .email-domain {
    padding: 14px 12px;
    min-width: 80px;
    font-size: 14px;
  }
  
  .request-code-btn {
    padding: 14px 16px;
    min-width: 100px;
    font-size: 14px;
  }
  
  .btn-login-submit {
    padding: 14px;
    font-size: 16px;
  }
}
</style>