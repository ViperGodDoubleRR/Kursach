<template>
  <div class="settings-page">
    <h2>Настройки</h2>
    
    <div class="settings-sections">
      <div class="settings-section">
        <h3>Профиль</h3>
        <div class="settings-form">
          <div class="form-group">
            <label>Почта</label>
            <input type="email" value="Фарн123" class="settings-input">
            <button class="change-btn">Изменить</button>
          </div>
          
          <div class="form-group">
            <label>Пароль</label>
            <input type="password" placeholder="••••••••" class="settings-input">
            <button class="change-btn">Изменить</button>
          </div>
        </div>
      </div>

      <div class="settings-section">
        <h3>Безопасность</h3>
        <div class="security-settings">
          <div class="security-item">
            <span>Двухфакторная аутентификация</span>
            <label class="toggle-switch">
              <input type="checkbox">
              <span class="toggle-slider"></span>
            </label>
          </div>
          
          <div class="security-item">
            <span>Уведомления о входе</span>
            <label class="toggle-switch">
              <input type="checkbox" checked>
              <span class="toggle-slider"></span>
            </label>
          </div>
        </div>
      </div>

      <div class="settings-section">
        <h3>Приватность</h3>
        <div class="privacy-settings">
          <div class="privacy-item">
            <span>Кто может видеть мои записи</span>
            <select class="settings-select">
              <option>Все</option>
              <option>Только друзья</option>
              <option>Только я</option>
            </select>
          </div>
          
          <div class="privacy-item">
            <span>Кто может писать мне сообщения</span>
            <select class="settings-select">
              <option>Все</option>
              <option>Только друзья</option>
              <option>Никто</option>
            </select>
          </div>
        </div>
      </div>

      <div class="settings-section">
        <h3>Пользователи</h3>
        <div class="users-section">
          <h4>Заблокированные пользователи</h4>
          <div class="blocked-users">
            <div class="blocked-user">
              <img src="https://via.placeholder.com/32" alt="" class="blocked-avatar">
              <span class="blocked-name">@spammer123</span>
              <button class="unblock-btn">Разблокировать</button>
            </div>
          </div>
        </div>
      </div>

      <div class="danger-zone">
        <h3>Опасная зона</h3>
        <button class="danger-btn">Удалить аккаунт</button>
      </div>
    </div>
  </div>
</template>

<script setup>
</script>

<style scoped>
.settings-page {
  max-width: 800px;
  margin: 0 auto;
}

.settings-page h2 {
  margin: 0 0 30px 0;
  color: #2c3e50;
  font-size: 24px;
}

.settings-sections {
  display: flex;
  flex-direction: column;
  gap: 30px;
}

.settings-section {
  background: white;
  border-radius: 12px;
  padding: 25px;
  box-shadow: 0 3px 10px rgba(0,0,0,0.05);
}

.settings-section h3 {
  margin: 0 0 20px 0;
  color: #2c3e50;
  font-size: 18px;
}

.form-group {
  margin-bottom: 20px;
  display: flex;
  align-items: center;
  gap: 15px;
}

.form-group label {
  width: 100px;
  font-weight: 500;
  color: #34495e;
}

.settings-input {
  flex: 1;
  padding: 10px 15px;
  border: 1px solid #ddd;
  border-radius: 8px;
  font-size: 14px;
}

.change-btn {
  padding: 10px 20px;
  background: #3498db;
  color: white;
  border: none;
  border-radius: 8px;
  cursor: pointer;
  font-size: 14px;
  transition: background 0.3s;
}

.change-btn:hover {
  background: #2980b9;
}

.security-settings,
.privacy-settings {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.security-item,
.privacy-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 15px 0;
  border-bottom: 1px solid #eee;
}

.privacy-item:last-child,
.security-item:last-child {
  border-bottom: none;
}

.settings-select {
  padding: 8px 15px;
  border: 1px solid #ddd;
  border-radius: 8px;
  background: white;
  font-size: 14px;
}

.toggle-switch {
  position: relative;
  display: inline-block;
  width: 50px;
  height: 24px;
}

.toggle-switch input {
  opacity: 0;
  width: 0;
  height: 0;
}

.toggle-slider {
  position: absolute;
  cursor: pointer;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: #ccc;
  transition: .4s;
  border-radius: 24px;
}

.toggle-slider:before {
  position: absolute;
  content: "";
  height: 16px;
  width: 16px;
  left: 4px;
  bottom: 4px;
  background-color: white;
  transition: .4s;
  border-radius: 50%;
}

input:checked + .toggle-slider {
  background-color: #3498db;
}

input:checked + .toggle-slider:before {
  transform: translateX(26px);
}

.users-section h4 {
  margin: 0 0 15px 0;
  color: #7f8c8d;
  font-size: 16px;
}

.blocked-users {
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.blocked-user {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px;
  background: #f8f9fa;
  border-radius: 8px;
}

.blocked-avatar {
  width: 32px;
  height: 32px;
  border-radius: 50%;
}

.blocked-name {
  flex: 1;
  font-size: 14px;
}

.unblock-btn {
  padding: 6px 15px;
  background: #e74c3c;
  color: white;
  border: none;
  border-radius: 6px;
  font-size: 13px;
  cursor: pointer;
  transition: background 0.3s;
}

.unblock-btn:hover {
  background: #c0392b;
}

.danger-zone {
  background: #fff5f5;
  border: 1px solid #feb2b2;
  border-radius: 12px;
  padding: 25px;
}

.danger-zone h3 {
  margin: 0 0 15px 0;
  color: #c53030;
}

.danger-btn {
  padding: 12px 25px;
  background: #e53e3e;
  color: white;
  border: none;
  border-radius: 8px;
  font-size: 14px;
  cursor: pointer;
  transition: background 0.3s;
}

.danger-btn:hover {
  background: #c53030;
}
</style>