<template>
  <div class="user-badge">
    <img src="https://via.placeholder.com/45" alt="Фото профиля" class="user-avatar">
    <div class="user-info">
      <div class="username">@Аггептуретну</div>
      <div class="user-status">Я просто лютый пацан зацепре сват</div>
    </div>
  </div>
</template>

<script setup>
</script>

<style scoped>
.user-badge {
  margin-top: auto;
  padding: 15px 10px;
  background: rgba(255,255,255,0.05);
  border-radius: 12px;
  display: flex;
  align-items: center;
  transition: background 0.3s;
}

.user-badge:hover {
  background: rgba(255,255,255,0.1);
}

.user-avatar {
  width: 45px;
  height: 45px;
  border-radius: 50%;
  border: 2px solid #3498db;
  margin-right: 12px;
}

.user-info {
  flex: 1;
}

.username {
  font-weight: 600;
  font-size: 14px;
  margin-bottom: 3px;
}

.user-status {
  font-size: 11px;
  color: #95a5a6;
  line-height: 1.3;
}
</style>