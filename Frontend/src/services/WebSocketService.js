// services/WebSocketService.js
export class WebSocketService {
  constructor(url) {
    this.url = url
    this.socket = null
    this.connected = false
    this.onMessageCallback = null
  }

  onMessage(callback) {
    this.onMessageCallback = callback
  }

  connect() {
    return new Promise((resolve, reject) => {
      try {
        this.socket = new WebSocket(this.url)

        this.socket.onopen = () => {
          this.connected = true
          resolve(true)
        }

        this.socket.onmessage = (event) => {
          let data = event.data
          try {
            if (typeof event.data === 'string' &&
               (event.data.startsWith('{') || event.data.startsWith('['))) {
              data = JSON.parse(event.data)
            } else {
              data = { message: event.data }
            }
          } catch {
            data = { message: event.data }
          }

          this.onMessageCallback?.(data)
        }

        this.socket.onerror = (e) => {
          this.connected = false
          reject(e)
        }

        this.socket.onclose = () => {
          this.connected = false
          this.socket = null
        }
      } catch (e) {
        reject(e)
      }
    })
  }

  send(message) {
    if (!this.isConnected()) return false
    this.socket.send(typeof message === 'string' ? message : JSON.stringify(message))
    return true
  }

  isConnected() {
    return this.socket && this.socket.readyState === WebSocket.OPEN
  }

  close() {
    this.socket?.close()
    this.connected = false
  }
}
