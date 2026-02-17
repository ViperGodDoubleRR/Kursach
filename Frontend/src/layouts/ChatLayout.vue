<template>
  <div class="chat-layout">
    <SidebarCompact />
    <div class="chat-content">
      <TopBar />
      <main class="chat-main-area">
        <router-view />
      </main>
    </div>
  </div>
</template>

<script setup>
import SidebarCompact from '@/components/SidebarCompact.vue'
import TopBar from '@/components/TopBar.vue'
</script>

<style scoped>
.chat-layout {
  display: flex;
  height: 100vh;
  font-family: Arial, sans-serif;
}

.chat-content {
  flex: 1;
  display: flex;
  flex-direction: column;
}

.chat-main-area {
  flex: 1;
  display: flex;
  overflow: hidden;
}
</style>