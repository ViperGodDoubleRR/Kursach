<template>
  <div class="profile-page">
    <div class="profile-header">
      <div class="profile-cover">
        <img src="https://via.placeholder.com/1200x300" alt="Обложка" class="cover-image">
      </div>
      <div class="profile-main">
        <img src="https://via.placeholder.com/120" alt="Аватар" class="profile-avatar">
        <div class="profile-info">
          <h2 class="profile-name">@Аггептуретну</h2>
          <p class="profile-bio">Я просто лютый пацан зацепре сват</p>
          <div class="profile-stats">
            <div class="stat">
              <span class="stat-number">127</span>
              <span class="stat-label">Записей</span>
            </div>
            <div class="stat">
              <span class="stat-number">1.2K</span>
              <span class="stat-label">Подписчиков</span>
            </div>
            <div class="stat">
              <span class="stat-number">543</span>
              <span class="stat-label">Подписок</span>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div class="profile-content">
      <div class="profile-sidebar">
        <div class="info-card">
          <h4>Образование</h4>
          <p>Полоцкий государственный Экономический колледж</p>
        </div>
        
        <div class="info-card">
          <h4>Контактная информация</h4>
          <div class="contact-info">
            <div class="contact-item">
              <span class="contact-label">Почта:</span>
              <span class="contact-value">Фарн123</span>
            </div>
          </div>
        </div>

        <div class="info-card">
          <h4>Безопасность</h4>
          <button class="security-btn">Изменить пароль</button>
        </div>
      </div>

      <div class="profile-posts">
        <h3>Мои записи</h3>
        
        <div class="user-post">
          <div class="post-text">
            <p>Мы под ноги Ей, передам!</p>
            <p>Мы под ноги идем бы!!!</p>
          </div>
          <div class="post-actions">
            <button class="action-btn">❤️ 24</button>
            <button class="action-btn">💬 8</button>
            <button class="action-btn">↪️ 3</button>
          </div>
        </div>

        <div class="user-post">
          <div class="post-text">
            <p>Решили выйти! Узнать! А что?</p>
            <p>Как про себя? Я переговорюсь!</p>
          </div>
          <div class="post-actions">
            <button class="action-btn">❤️ 42</button>
            <button class="action-btn">💬 12</button>
            <button class="action-btn">↪️ 5</button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
</script>

<style scoped>
.profile-page {
  max-width: 1200px;
  margin: 0 auto;
}

.profile-header {
  background: white;
  border-radius: 15px;
  overflow: hidden;
  box-shadow: 0 5px 15px rgba(0,0,0,0.08);
  margin-bottom: 30px;
}

.cover-image {
  width: 100%;
  height: 200px;
  object-fit: cover;
}

.profile-main {
  padding: 0 40px 30px;
  display: flex;
  align-items: flex-end;
  margin-top: -60px;
  position: relative;
}

.profile-avatar {
  width: 120px;
  height: 120px;
  border-radius: 50%;
  border: 5px solid white;
  box-shadow: 0 5px 15px rgba(0,0,0,0.1);
}

.profile-info {
  margin-left: 30px;
  flex: 1;
}

.profile-name {
  font-size: 28px;
  margin: 0 0 10px 0;
  color: #2c3e50;
}

.profile-bio {
  font-size: 16px;
  color: #7f8c8d;
  margin: 0 0 20px 0;
  line-height: 1.5;
}

.profile-stats {
  display: flex;
  gap: 30px;
}

.stat {
  text-align: center;
}

.stat-number {
  display: block;
  font-size: 20px;
  font-weight: 600;
  color: #2c3e50;
}

.stat-label {
  font-size: 14px;
  color: #7f8c8d;
}

.profile-content {
  display: flex;
  gap: 30px;
}

.profile-sidebar {
  width: 300px;
  flex-shrink: 0;
}

.info-card {
  background: white;
  border-radius: 12px;
  padding: 20px;
  margin-bottom: 20px;
  box-shadow: 0 3px 10px rgba(0,0,0,0.05);
}

.info-card h4 {
  margin: 0 0 15px 0;
  color: #2c3e50;
  font-size: 16px;
}

.contact-info {
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.contact-item {
  display: flex;
  justify-content: space-between;
  padding: 8px 0;
  border-bottom: 1px solid #eee;
}

.contact-label {
  color: #7f8c8d;
  font-size: 14px;
}

.security-btn {
  width: 100%;
  padding: 12px;
  background: #e8f4fc;
  color: #3498db;
  border: 1px solid #3498db;
  border-radius: 8px;
  cursor: pointer;
  font-size: 14px;
  transition: all 0.3s;
}

.security-btn:hover {
  background: #3498db;
  color: white;
}

.profile-posts {
  flex: 1;
}

.profile-posts h3 {
  margin: 0 0 20px 0;
  color: #2c3e50;
}

.user-post {
  background: white;
  border-radius: 12px;
  padding: 20px;
  margin-bottom: 15px;
  box-shadow: 0 3px 10px rgba(0,0,0,0.05);
}

.post-text p {
  margin: 0 0 10px 0;
  line-height: 1.5;
  color: #34495e;
}

.post-actions {
  display: flex;
  gap: 15px;
  margin-top: 15px;
  padding-top: 15px;
  border-top: 1px solid #eee;
}

.action-btn {
  background: #f8f9fa;
  border: 1px solid #e0e0e0;
  padding: 8px 15px;
  border-radius: 20px;
  font-size: 14px;
  cursor: pointer;
  transition: all 0.3s;
}

.action-btn:hover {
  background: #e9ecef;
  transform: translateY(-1px);
}
</style>