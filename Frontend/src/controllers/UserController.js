import { WebSocketService } from '../services/WebSocketService'

export class UserController {
  constructor(url = 'ws://localhost:5282/ws') {
    this.ws = new WebSocketService(url)
    this.currentCallback = null
    this.currentEmail = null
  }

  async connect() {
    await this.ws.connect()
    this.ws.onMessage((data) => {
      if (this.currentCallback) {
        const cb = this.currentCallback
        this.currentCallback = null
        cb(data)
      }
    })
  }
  onMessage(callback) {
    if (!this.socket) return
    this.socket.onmessage = (event) => callback(JSON.parse(event.data))
  }

  setCurrentEmail(email) {
    this.currentEmail = email
  }

send(action, data, callback) {
  if (this.currentCallback) {
    console.warn('Overwriting previous callback')
  }
  this.currentCallback = callback
  return this.ws.send({
    entity: 'user',
    action,
    data
  })
}
  sendCodeToEmailResetPassword(email, callback) {
    this.setCurrentEmail(email)
    return this.send('send-code-reset', { Email: email }, callback)
  }

 sendResetPassword(newPassword, callback) {
    if (!this.currentEmail) throw new Error("Email не установлен")
    if (!this.codeVerified) throw new Error("Код не подтверждён")
    return this.send('reset-password', { Email: this.currentEmail, Password: newPassword }, callback)
  }

  sendCodeToEmail(email, callback) {
    this.setCurrentEmail(email)
    return this.send('send-code-newuser', { Email: email }, callback)
  }

  verifyCode(code, email) {
  return new Promise((resolve) => {
    this.send('verify-code', { Email: email, Code: code }, (data) => {
      if (data.success) {
        this.codeVerified = true
        resolve(true)
      } else {
        resolve(false)
      }
    })
  })
}

 registerUser(userData, callback) {
  const payload = {
    Email: userData.email ?? this.currentEmail,
  Login: userData.login,
  Password: userData.password,
  Description: userData.description,
  TagUser: userData.tagUser
  }

  return this.send('registration-user', payload, callback)
}


  deleteUserCodeSync(email) {
  try {
    this.ws.send({
      entity: 'user',
      action: 'delete-user-code',
      data: { Email: email }
    })
  } catch (e) {
    console.warn('Ошибка при удалении кода пользователя:', e)
  }
}

  deleteUserCode(email, callback) {
    return this.send('delete-user-code', { Email: email }, callback)
  }
  async login(email, password, code) {
    const codeOk = await this.verifyCode(code, email)
    if (!codeOk) throw new Error('Неверный код подтверждения')

    const passwordOk = await this.checkPassword(email, password)
    if (!passwordOk) throw new Error('Неверный пароль')

    localStorage.setItem('userEmail', email)
    return true
  }
  checkPassword(email, password) {
  return new Promise((resolve) => {
    this.send('check-password', { Email: email, Password: password }, (data) => {
      resolve(data.success === true)
    })
  })
}
  disconnect() {
    this.ws.close()
  }
}
