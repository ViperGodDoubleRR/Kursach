<template>
  <div class="home-page">
    <div class="welcome-card">
      <h2>Ученики на 2022 годы</h2>
      <p>Главная страница</p>
    </div>
    
    <div class="posts-section">
      <h3>Записи</h3>
      <div class="post-card">
        <div class="post-header">
          <span class="post-author">Активу</span>
          <span class="post-time">• Сегодня</span>
        </div>
        <p class="post-content">для записи или ваши предки обязаны: Жители с этим……</p>
        <div class="post-footer">
          <span class="post-category">Компания</span>
        </div>
      </div>
      
      <div class="post-card">
        <div class="post-header">
          <span class="post-author">Активу</span>
        </div>
        <p class="post-content">Музыкальная страница</p>
      </div>
    </div>
  </div>
</template>

<script setup>
</script>

<style scoped>
.home-page {
  max-width: 800px;
  margin: 0 auto;
}

.welcome-card {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  padding: 25px;
  border-radius: 15px;
  margin-bottom: 30px;
  box-shadow: 0 10px 20px rgba(0,0,0,0.1);
}

.welcome-card h2 {
  margin: 0 0 10px 0;
  font-size: 24px;
}

.posts-section h3 {
  font-size: 20px;
  margin-bottom: 20px;
  color: #2c3e50;
}

.post-card {
  background: white;
  border-radius: 12px;
  padding: 20px;
  margin-bottom: 15px;
  box-shadow: 0 3px 10px rgba(0,0,0,0.08);
  border: 1px solid #eee;
}

.post-header {
  display: flex;
  align-items: center;
  margin-bottom: 10px;
  font-size: 14px;
}

.post-author {
  font-weight: 600;
  color: #3498db;
}

.post-time {
  color: #95a5a6;
  margin-left: 8px;
}

.post-content {
  margin: 10px 0;
  line-height: 1.5;
  color: #34495e;
}

.post-footer {
  margin-top: 15px;
  padding-top: 10px;
  border-top: 1px solid #eee;
}

.post-category {
  background: #e8f4fc;
  color: #2980b9;
  padding: 4px 10px;
  border-radius: 20px;
  font-size: 12px;
  font-weight: 500;
}
</style>