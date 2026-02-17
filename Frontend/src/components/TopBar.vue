<template>
  <header class="topbar">
    <div class="topbar-left">
      <h1 class="page-title">{{ currentPageTitle }}</h1>
    </div>
    <div class="topbar-right">
      <div class="user-menu">
        <span class="user-status">Online</span>
        <button class="notifications-btn">🔔</button>
      </div>
    </div>
  </header>
</template>

<script setup>
import { computed } from 'vue'
import { useRoute } from 'vue-router'

const route = useRoute()

const currentPageTitle = computed(() => {
  const titles = {
    'home': 'Главная страница',
    'messages': 'Сообщения',
    'chat': 'Чат',
    'profile': 'Профиль',
    'settings': 'Настройки',
    'comments': 'Комментарии'
  }
  return titles[route.name] || 'Страница'
})
</script>

<style scoped>
.topbar {
  background: white;
  padding: 0 30px;
  height: 70px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  border-bottom: 1px solid #e0e0e0;
  box-shadow: 0 2px 4px rgba(0,0,0,0.05);
}

.page-title {
  font-size: 22px;
  font-weight: 600;
  margin: 0;
  color: #2c3e50;
}

.user-menu {
  display: flex;
  align-items: center;
  gap: 20px;
}

.user-status {
  font-size: 14px;
  color: #27ae60;
  font-weight: 500;
}

.notifications-btn {
  background: none;
  border: none;
  font-size: 20px;
  cursor: pointer;
  padding: 8px;
  border-radius: 50%;
  transition: background 0.3s;
}

.notifications-btn:hover {
  background: #f5f5f5;
}
</style>