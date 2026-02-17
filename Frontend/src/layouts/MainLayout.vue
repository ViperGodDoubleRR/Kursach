<template>
  <div class="app-layout">
    <Sidebar />
    <div class="main-content">
      <TopBar />
      <main class="content-area">
        <router-view />
      </main>
    </div>
  </div>
</template>

<script setup>
import Sidebar from '@/components/Sidebar.vue'
import TopBar from '@/components/TopBar.vue'
</script>

<style scoped>
.app-layout {
  display: flex;
  height: 100vh;
  font-family: Arial, sans-serif;
}

.main-content {
  flex: 1;
  display: flex;
  flex-direction: column;
  background: #f8f9fa;
}

.content-area {
  flex: 1;
  padding: 20px;
  overflow-y: auto;
}
</style>