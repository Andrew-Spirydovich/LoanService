<template>
  <div>
    <nav class="nav-bar">
      <router-link to="/loans" class="nav-btn" :class="{ active: $route.path === '/loans' }">
        Список заявок
      </router-link>
      <router-link to="/add-loan" class="nav-btn" :class="{ active: $route.path === '/add-loan' }">
        Создать заявку
      </router-link>
    </nav>

    <router-view />
  </div>
</template>

<style scoped>
.nav-bar {
  display: flex;
  justify-content: center;
  gap: 20px;
  margin: 20px 0;
}

.nav-btn {
  padding: 10px 20px;
  background-color: #007bff;
  color: #fff;
  font-weight: 600;
  border-radius: 8px;
  text-decoration: none;
  transition: background-color 0.2s, transform 0.2s;
}

.nav-btn:hover {
  background-color: #0056b3;
  transform: scale(1.05);
}

.nav-btn.active {
  background-color: #004080;
  box-shadow: 0 4px 8px rgba(0,0,0,0.2);
}
</style>