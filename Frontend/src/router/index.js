import { createRouter, createWebHistory } from 'vue-router'

import RegPage from '../page/RegPage.vue'
import AuthPage from '../page/AuthPage.vue'
import ResetPasswordPage from '../page/ResetPasswordPage.vue'

import MainLayout from '@/layouts/MainLayout.vue'
import ChatLayout from '@/layouts/ChatLayout.vue'

import HomePage from '@/page/HomePage.vue'
import MessagesPage from '@/page/MessagesPage.vue'
import ProfilePage from '@/page/ProfilePage.vue'
import SettingsPage from '@/page/SettingsPage.vue'
import CommentsPage from '@/page/CommentsPage.vue'
import MessagesChatPage from '@/page/MessagesChatPage.vue'

const routes = [
  { path: '/reg', name: 'reg', component: RegPage },
  { path: '/auth', name: 'auth', component: AuthPage },
  { path: '/reset-password', name: 'reset-password', component: ResetPasswordPage },

  {
    path: '/',
    component: MainLayout,
    children: [
      { path: '', name: 'home', component: HomePage },
      { path: 'messages', name: 'messages', component: MessagesPage },
      { path: 'profile', name: 'profile', component: ProfilePage },
      { path: 'settings', name: 'settings', component: SettingsPage },
      { path: 'comments', name: 'comments', component: CommentsPage },
    ],
  },

  {
    path: '/chat/:id',
    component: ChatLayout,
    children: [
      { path: '', name: 'chat', component: MessagesChatPage },
    ],
  },
]

export const router = createRouter({
  history: createWebHistory(),
  routes,
})
