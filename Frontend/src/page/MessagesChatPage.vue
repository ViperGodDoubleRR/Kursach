<template>
  <div class="chat-page">
    <!-- Список чатов (компактный) -->
    <div class="chats-sidebar-compact">
      <div class="chats-list-compact">
        <div 
          v-for="chat in chats" 
          :key="chat.id" 
          class="chat-item-compact"
          :class="{ active: activeChatId === chat.id }"
          @click="activeChatId = chat.id"
        >
          <img :src="chat.avatar" :alt="chat.name" class="chat-avatar-compact">
          <div class="unread-indicator" v-if="chat.unread"></div>
        </div>
      </div>
    </div>
    
    <!-- Окно чата -->
    <div class="chat-window">
      <!-- Заголовок чата -->
      <div class="chat-header">
        <div class="chat-header-info">
          <img :src="activeChat.avatar" :alt="activeChat.name" class="chat-header-avatar">
          <div>
            <h3 class="chat-header-name">{{ activeChat.name }}</h3>
            <div class="chat-header-status">В сети</div>
          </div>
        </div>
        <div class="chat-header-actions">
          <button class="chat-action-btn">📎</button>
          <button class="chat-action-btn">🔍</button>
          <button class="chat-action-btn">⋮</button>
        </div>
      </div>
      
      <!-- Сообщения -->
      <div class="messages-container">
        <div 
          v-for="(message, index) in messages" 
          :key="index" 
          class="message"
          :class="{ 'my-message': message.isMine }"
        >
          <div class="message-content">
            {{ message.text }}
            <div class="message-time">{{ message.time }}</div>
          </div>
        </div>
      </div>
      
      <!-- Поле ввода -->
      <div class="message-input-container">
        <input 
          v-model="newMessage" 
          @keyup.enter="sendMessage"
          type="text" 
          placeholder="Введите сообщение..."
          class="message-input"
        >
        <button @click="sendMessage" class="send-btn">Отправить</button>
      </div>
    </div>
    
    <!-- Информация о чате -->
    <div class="chat-info-sidebar">
      <h4>Информация о чате</h4>
      <div class="chat-info-section">
        <h5>Участники</h5>
        <div class="participant">
          <img :src="activeChat.avatar" alt="" class="participant-avatar">
          <span>{{ activeChat.name }}</span>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'
import { useRoute } from 'vue-router'

const route = useRoute()
const activeChatId = ref(parseInt(route.params.id) || 1)
const newMessage = ref('')

const chats = ref([
  {
    id: 1,
    name: 'Кучерявый(потерянное поколение)',
    avatar: 'https://via.placeholder.com/40',
    unread: 3
  },
  {
    id: 2,
    name: 'Амбэсадор',
    avatar: 'https://via.placeholder.com/40'
  }
])

const messages = ref([
  { text: 'Что?', time: '25:53', isMine: false },
  { text: 'Брат, я закрываю танки потому что это пропаганда опасных действий', time: '35:33', isMine: false },
  { text: 'В суд подал ссорячник но на это в смотреть не могу', time: '35:34', isMine: false },
  { text: 'глаза, а удалено танки', time: '35:55', isMine: true },
  { text: 'Текст', time: '20:26', isMine: true },
  { text: 'Го в варфик', time: '20:26', isMine: true },
  { text: 'Го в варфик', time: '20:26', isMine: false }
])

const activeChat = computed(() => {
  return chats.value.find(chat => chat.id === activeChatId.value) || chats.value[0]
})

const sendMessage = () => {
  if (newMessage.value.trim()) {
    messages.value.push({
      text: newMessage.value,
      time: new Date().getHours() + ':' + new Date().getMinutes().toString().padStart(2, '0'),
      isMine: true
    })
    newMessage.value = ''
  }
}
</script>

<style scoped>
.chat-page {
  display: flex;
  height: 100%;
}

.chats-sidebar-compact {
  width: 70px;
  background: #f8f9fa;
  border-right: 1px solid #eee;
  padding: 20px 0;
}

.chats-list-compact {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 15px;
}

.chat-item-compact {
  position: relative;
  cursor: pointer;
  padding: 5px;
  border-radius: 10px;
  transition: background 0.3s;
}

.chat-item-compact:hover {
  background: #e9ecef;
}

.chat-item-compact.active {
  background: #e3f2fd;
}

.chat-avatar-compact {
  width: 45px;
  height: 45px;
  border-radius: 50%;
}

.unread-indicator {
  position: absolute;
  top: 5px;
  right: 5px;
  width: 10px;
  height: 10px;
  background: #e74c3c;
  border-radius: 50%;
  border: 2px solid #f8f9fa;
}

.chat-window {
  flex: 1;
  display: flex;
  flex-direction: column;
  background: white;
}

.chat-header {
  padding: 15px 20px;
  border-bottom: 1px solid #eee;
  display: flex;
  justify-content: space-between;
  align-items: center;
  background: white;
}

.chat-header-info {
  display: flex;
  align-items: center;
  gap: 12px;
}

.chat-header-avatar {
  width: 40px;
  height: 40px;
  border-radius: 50%;
}

.chat-header-name {
  margin: 0;
  font-size: 16px;
  color: #2c3e50;
}

.chat-header-status {
  font-size: 12px;
  color: #27ae60;
}

.chat-header-actions {
  display: flex;
  gap: 10px;
}

.chat-action-btn {
  background: none;
  border: none;
  font-size: 18px;
  cursor: pointer;
  padding: 8px;
  border-radius: 50%;
  transition: background 0.3s;
}

.chat-action-btn:hover {
  background: #f5f5f5;
}

.messages-container {
  flex: 1;
  padding: 20px;
  overflow-y: auto;
  background: #fafafa;
  display: flex;
  flex-direction: column;
  gap: 15px;
}

.message {
  display: flex;
  max-width: 70%;
}

.message.my-message {
  align-self: flex-end;
}

.message-content {
  background: white;
  padding: 12px 15px;
  border-radius: 15px;
  box-shadow: 0 2px 5px rgba(0,0,0,0.05);
  position: relative;
}

.my-message .message-content {
  background: #e3f2fd;
}

.message-time {
  font-size: 11px;
  color: #95a5a6;
  margin-top: 5px;
  text-align: right;
}

.message-input-container {
  padding: 15px 20px;
  border-top: 1px solid #eee;
  background: white;
  display: flex;
  gap: 10px;
}

.message-input {
  flex: 1;
  padding: 12px 15px;
  border: 1px solid #ddd;
  border-radius: 25px;
  font-size: 14px;
  outline: none;
}

.message-input:focus {
  border-color: #3498db;
}

.send-btn {
  background: #3498db;
  color: white;
  border: none;
  padding: 0 25px;
  border-radius: 25px;
  font-size: 14px;
  cursor: pointer;
  transition: background 0.3s;
}

.send-btn:hover {
  background: #2980b9;
}

.chat-info-sidebar {
  width: 250px;
  background: #f8f9fa;
  border-left: 1px solid #eee;
  padding: 20px;
}

.chat-info-sidebar h4 {
  margin: 0 0 20px 0;
  color: #2c3e50;
}

.chat-info-section {
  margin-bottom: 25px;
}

.chat-info-section h5 {
  margin: 0 0 10px 0;
  color: #7f8c8d;
  font-size: 14px;
}

.participant {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 8px;
  border-radius: 8px;
  transition: background 0.3s;
}

.participant:hover {
  background: #e9ecef;
}

.participant-avatar {
  width: 32px;
  height: 32px;
  border-radius: 50%;
}
</style>