<template>
  <div class="comments-page">
    <h2>Мои комментарии</h2>
    
    <div class="comments-filters">
      <button class="filter-btn active">Все</button>
      <button class="filter-btn">Новые</button>
      <button class="filter-btn">Популярные</button>
    </div>

    <div class="comments-list">
      <div class="comment-card">
        <div class="comment-header">
          <img src="https://via.placeholder.com/40" alt="Автор" class="comment-author-avatar">
          <div class="comment-author-info">
            <div class="comment-author-name">Кучерявый</div>
            <div class="comment-post-title">Пост: "Музыкальная страница"</div>
          </div>
          <div class="comment-time">35:33</div>
        </div>
        
        <div class="comment-content">
          <p>Брат, я закрываю танки потому что это пропаганда опасных действий</p>
        </div>
        
        <div class="comment-actions">
          <button class="comment-action-btn">Ответить</button>
          <button class="comment-action-btn">❤️ 12</button>
        </div>
      </div>

      <div class="comment-card">
        <div class="comment-header">
          <img src="https://via.placeholder.com/40" alt="Автор" class="comment-author-avatar">
          <div class="comment-author-info">
            <div class="comment-author-name">Вы</div>
            <div class="comment-post-title">В ответ Кучерявому</div>
          </div>
          <div class="comment-time">35:55</div>
        </div>
        
        <div class="comment-content">
          <p>глаза, а удалено танки</p>
        </div>
        
        <div class="comment-actions">
          <button class="comment-action-btn">Изменить</button>
          <button class="comment-action-btn">Удалить</button>
        </div>
      </div>

      <div class="comment-card">
        <div class="comment-header">
          <img src="https://via.placeholder.com/40" alt="Автор" class="comment-author-avatar">
          <div class="comment-author-info">
            <div class="comment-author-name">Кучерявый</div>
            <div class="comment-post-title">Пост: "Го в варфик"</div>
          </div>
          <div class="comment-time">25:53</div>
        </div>
        
        <div class="comment-content">
          <p>Что?</p>
        </div>
        
        <div class="comment-actions">
          <button class="comment-action-btn">Ответить</button>
          <button class="comment-action-btn">❤️ 5</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
</script>

<style scoped>
.comments-page {
  max-width: 800px;
  margin: 0 auto;
}

.comments-page h2 {
  margin: 0 0 25px 0;
  color: #2c3e50;
  font-size: 24px;
}

.comments-filters {
  display: flex;
  gap: 10px;
  margin-bottom: 25px;
  padding-bottom: 15px;
  border-bottom: 1px solid #eee;
}

.filter-btn {
  padding: 8px 20px;
  background: #f8f9fa;
  border: 1px solid #e0e0e0;
  border-radius: 20px;
  font-size: 14px;
  cursor: pointer;
  transition: all 0.3s;
}

.filter-btn:hover {
  background: #e9ecef;
}

.filter-btn.active {
  background: #3498db;
  color: white;
  border-color: #3498db;
}

.comments-list {
  display: flex;
  flex-direction: column;
  gap: 15px;
}

.comment-card {
  background: white;
  border-radius: 12px;
  padding: 20px;
  box-shadow: 0 3px 10px rgba(0,0,0,0.05);
  border: 1px solid #eee;
}

.comment-header {
  display: flex;
  align-items: center;
  margin-bottom: 15px;
  gap: 12px;
}

.comment-author-avatar {
  width: 40px;
  height: 40px;
  border-radius: 50%;
}

.comment-author-info {
  flex: 1;
}

.comment-author-name {
  font-weight: 600;
  color: #2c3e50;
  margin-bottom: 3px;
}

.comment-post-title {
  font-size: 12px;
  color: #7f8c8d;
}

.comment-time {
  font-size: 12px;
  color: #95a5a6;
}

.comment-content {
  margin-bottom: 15px;
}

.comment-content p {
  margin: 0;
  line-height: 1.5;
  color: #34495e;
}

.comment-actions {
  display: flex;
  gap: 10px;
  padding-top: 15px;
  border-top: 1px solid #f5f5f5;
}

.comment-action-btn {
  padding: 6px 15px;
  background: #f8f9fa;
  border: 1px solid #e0e0e0;
  border-radius: 15px;
  font-size: 13px;
  cursor: pointer;
  transition: all 0.3s;
}

.comment-action-btn:hover {
  background: #e9ecef;
}
</style>