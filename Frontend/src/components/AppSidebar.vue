<!-- Изменить имя файла с Sidebar.vue на AppSidebar.vue -->
<!-- И обновить содержимое: -->
<template>
  <div class="sidebar">
    <!-- Логотип и колледж -->
    <div class="logo-section">
      <div class="logo">[ЛОГО]</div>
      <div class="college-name">Полоцкий государственный экономический колледж</div>
    </div>
    
    <!-- Навигация -->
    <nav class="nav-menu">
      <router-link 
        v-for="item in menuItems" 
        :key="item.path" 
        :to="item.path"
        class="nav-item"
        active-class="active"
      >
        <span class="nav-icon">{{ item.icon }}</span>
        <span class="nav-text">{{ item.name }}</span>
      </router-link>
    </nav>
    
    <!-- Профиль пользователя -->
    <UserBadge />
  </div>
</template>

<script setup>
import UserBadge from './UserBadge.vue'

const menuItems = [
  { path: '/', name: 'Главная', icon: '🏠' },
  { path: '/messages', name: 'Сообщения', icon: '💬' },
  { path: '/comments', name: 'Комментарии', icon: '💭' },
  { path: '/profile', name: 'Профиль', icon: '👤' },
  { path: '/settings', name: 'Настройки', icon: '⚙️' }
]
</script>

<style scoped>
.sidebar {
  width: 280px;
  background: linear-gradient(180deg, #2c3e50 0%, #1a2530 100%);
  color: white;
  display: flex;
  flex-direction: column;
  padding: 25px 15px;
  box-shadow: 2px 0 10px rgba(0,0,0,0.1);
}

.logo-section {
  margin-bottom: 40px;
  padding: 0 10px;
  text-align: center;
}

.logo {
  font-size: 32px;
  margin-bottom: 10px;
  color: #3498db;
}

.college-name {
  font-size: 13px;
  color: #bdc3c7;
  line-height: 1.4;
  font-weight: 300;
}

.nav-menu {
  flex: 1;
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.nav-item {
  display: flex;
  align-items: center;
  padding: 14px 20px;
  text-decoration: none;
  color: #ecf0f1;
  border-radius: 10px;
  transition: all 0.3s ease;
  font-size: 15px;
}

.nav-item:hover {
  background: rgba(255,255,255,0.1);
  transform: translateX(5px);
}

.nav-item.active {
  background: #3498db;
  font-weight: 600;
  box-shadow: 0 4px 6px rgba(52, 152, 219, 0.3);
}

.nav-icon {
  margin-right: 15px;
  font-size: 20px;
  width: 24px;
  text-align: center;
}
</style>