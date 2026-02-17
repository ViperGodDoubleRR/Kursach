<template>
  <div class="sidebar-compact">
    <!-- Только иконки -->
    <nav class="nav-compact">
      <router-link 
        v-for="item in menuItems" 
        :key="item.path" 
        :to="item.path"
        class="nav-icon-item"
        active-class="active"
        :title="item.name"
      >
        <span class="nav-icon">{{ item.icon }}</span>
      </router-link>
    </nav>
    
    <!-- Компактный профиль -->
    <div class="user-compact">
      <img src="https://via.placeholder.com/36" alt="Фото" class="user-photo-compact">
    </div>
  </div>
</template>

<script setup>
const menuItems = [
  { path: '/', name: 'Главная', icon: '🏠' },
  { path: '/messages', name: 'Сообщения', icon: '💬' },
  { path: '/comments', name: 'Комментарии', icon: '💭' },
  { path: '/profile', name: 'Профиль', icon: '👤' },
  { path: '/settings', name: 'Настройки', icon: '⚙️' }
]
</script>

<style scoped>
.sidebar-compact {
  width: 70px;
  background: linear-gradient(180deg, #2c3e50 0%, #1a2530 100%);
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 25px 0;
}

.nav-compact {
  display: flex;
  flex-direction: column;
  gap: 20px;
  flex: 1;
  align-items: center;
}

.nav-icon-item {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 45px;
  height: 45px;
  border-radius: 10px;
  color: white;
  text-decoration: none;
  transition: all 0.3s ease;
  font-size: 20px;
}

.nav-icon-item:hover {
  background: rgba(255,255,255,0.1);
}

.nav-icon-item.active {
  background: #3498db;
  box-shadow: 0 4px 6px rgba(52, 152, 219, 0.3);
}

.user-compact {
  margin-top: auto;
  padding: 15px 0;
}

.user-photo-compact {
  width: 36px;
  height: 36px;
  border-radius: 50%;
  border: 2px solid #3498db;
}
</style>