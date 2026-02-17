<template>
  <div class="messages-page">
    <div class="messages-container">
      <!-- Список чатов -->
      <div class="chats-sidebar">
        <div class="chats-header">
          <h3>Сообщения</h3>
          <button class="new-chat-btn">+ Новый чат</button>
        </div>
        
        <div class="chats-list">
          <div 
            v-for="chat in chats" 
            :key="chat.id" 
            class="chat-item"
            @click="$router.push(`/chat/${chat.id}`)"
          >
            <img :src="chat.avatar" :alt="chat.name" class="chat-avatar">
            <div class="chat-info">
              <div class="chat-name">{{ chat.name }}</div>
              <div class="chat-last-message">{{ chat.lastMessage }}</div>
            </div>
            <div class="chat-meta">
              <div class="chat-time">{{ chat.time }}</div>
              <div v-if="chat.unread" class="unread-badge">{{ chat.unread }}</div>
            </div>
          </div>
        </div>
      </div>
      
      <!-- Выбранный чат -->
      <div class="chat-main">
        <div class="empty-chat">
          <div class="empty-icon">💬</div>
          <h3>Выберите чат</h3>
          <p>Выберите диалог из списка слева, чтобы начать общение</p>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'

const chats = ref([
  {
    id: 1,
    name: 'Кучерявый(потерянное поколение)',
    avatar: 'https://via.placeholder.com/40',
    lastMessage: 'Что?',
    time: '25:53',
    unread: 3
  },
  {
    id: 2,
    name: 'Амбэсадор',
    avatar: 'https://via.placeholder.com/40',
    lastMessage: 'Привет!',
    time: '02:34'
  },
  {
    id: 3,
    name: 'Библиотека',
    avatar: 'https://via.placeholder.com/40',
    lastMessage: 'Новые книги',
    time: '02:04'
  }
])
</script>

<style scoped>
.messages-page {
  height: calc(100vh - 120px);
}

.messages-container {
  display: flex;
  height: 100%;
  background: white;
  border-radius: 12px;
  overflow: hidden;
  box-shadow: 0 3px 10px rgba(0,0,0,0.08);
}

.chats-sidebar {
  width: 350px;
  border-right: 1px solid #eee;
  display: flex;
  flex-direction: column;
}

.chats-header {
  padding: 20px;
  border-bottom: 1px solid #eee;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.chats-header h3 {
  margin: 0;
  font-size: 18px;
  color: #2c3e50;
}

.new-chat-btn {
  background: #3498db;
  color: white;
  border: none;
  padding: 8px 15px;
  border-radius: 20px;
  font-size: 14px;
  cursor: pointer;
  transition: background 0.3s;
}

.new-chat-btn:hover {
  background: #2980b9;
}

.chats-list {
  flex: 1;
  overflow-y: auto;
}

.chat-item {
  display: flex;
  align-items: center;
  padding: 15px 20px;
  border-bottom: 1px solid #f5f5f5;
  cursor: pointer;
  transition: background 0.2s;
}

.chat-item:hover {
  background: #f8f9fa;
}

.chat-avatar {
  width: 45px;
  height: 45px;
  border-radius: 50%;
  margin-right: 15px;
}

.chat-info {
  flex: 1;
  min-width: 0;
}

.chat-name {
  font-weight: 600;
  margin-bottom: 4px;
  color: #2c3e50;
}

.chat-last-message {
  font-size: 13px;
  color: #7f8c8d;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.chat-meta {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  gap: 5px;
}

.chat-time {
  font-size: 12px;
  color: #95a5a6;
}

.unread-badge {
  background: #e74c3c;
  color: white;
  font-size: 12px;
  padding: 2px 8px;
  border-radius: 10px;
  min-width: 20px;
  text-align: center;
}

.chat-main {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #fafafa;
}

.empty-chat {
  text-align: center;
  color: #7f8c8d;
}

.empty-icon {
  font-size: 60px;
  margin-bottom: 20px;
}

.empty-chat h3 {
  margin: 0 0 10px 0;
  color: #2c3e50;
}
</style>