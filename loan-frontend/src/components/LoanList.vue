<script setup>
import { useLoans } from "@/composables/useLoans";

const { loans, loading, filters, toggleLoanStatus } = useLoans();
</script>

<template>
  <div class="container">
    <h1>Список заявок</h1>

    <div class="filters">
      <label>
        Статус:
        <select v-model="filters.status">
          <option value="all">Все</option>
          <option value="published">Опубликованные</option>
          <option value="unpublished">Снятые с публикации</option>
        </select>
      </label>

      <label>
        Сумма от:
        <input type="number" v-model="filters.minAmount" placeholder="мин." />
      </label>
      <label>
        до:
        <input type="number" v-model="filters.maxAmount" placeholder="макс." />
      </label>

      <label>
        Срок от:
        <input type="number" v-model="filters.minTerm" placeholder="мин. дней" />
      </label>
      <label>
        до:
        <input type="number" v-model="filters.maxTerm" placeholder="макс. дней" />
      </label>
    </div>

    <table class="loan-table">
      <thead>
      <tr>
        <th>Номер</th>
        <th>Сумма</th>
        <th>Срок займа</th>
        <th>Процентная ставка</th>
        <th>Статус</th>
        <th>Дата создания</th>
        <th>Действия</th>
      </tr>
      </thead>
      <tbody>
      <tr v-for="loan in loans" :key="loan.number">
        <td data-label="Номер">{{ loan.number }}</td>
        <td data-label="Сумма">{{ loan.amount.toFixed(2) }}</td>
        <td data-label="Срок займа">{{ loan.termValue }}</td>
        <td data-label="Процентная ставка">{{ loan.interestValue.toFixed(2) }}%</td>
        <td data-label="Статус">
          <span :class="['status', loan.status === 0 ? 'published' : 'unpublished']">
            {{ loan.statusText }}
          </span>
        </td>
        <td data-label="Дата создания">{{ new Date(loan.createdAt).toLocaleDateString() }}</td>
        <td data-label="Действия">
          <button class="status-btn" @click="toggleLoanStatus(loan)">
            {{ loan.status === 0 ? 'Снять с публикации' : 'Опубликовать' }}
          </button>
        </td>
      </tr>
      </tbody>
    </table>

    <div v-if="loading">Загрузка...</div>
    <div v-if="!loading && loans.length === 0" class="no-loans">Заявки не найдены</div>
  </div>
</template>

<style scoped>
.container {
  max-width: 1100px;
  margin: 40px auto;
  padding: 0 15px;
  font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
}

h1 {
  text-align: center;
  margin-bottom: 20px;
}

.filters {
  display: flex;
  flex-wrap: wrap;
  gap: 15px;
  margin-bottom: 20px;
  justify-content: center;
}

.filters label {
  display: flex;
  flex-direction: column;
  font-size: 0.9rem;
}

.filters input,
.filters select {
  padding: 6px 8px;
  border-radius: 6px;
  border: 1px solid #ccc;
}

.loan-table {
  width: 100%;
  border-collapse: separate;
  border-spacing: 0;
  overflow: hidden;
  border-radius: 10px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}

.loan-table thead {
  background-color: #1e1e2f;
  color: #fff;
  font-weight: 600;
}

.loan-table th,
.loan-table td {
  padding: 12px 16px;
  text-align: center;
  border-bottom: 1px solid #ccc;
}

.loan-table tbody tr {
  background-color: #e8e8ee;
  color: #1e1e2f;
  transition: transform 0.2s, background-color 0.2s;
}

.loan-table tbody tr:hover {
  background-color: #d0d0e0;
  transform: scale(1.01);
}

.status {
  display: inline-block;
  padding: 4px 10px;
  border-radius: 12px;
  font-weight: 600;
  color: #fff;
  font-size: 0.85rem;
}

.published {
  background-color: #4caf50;
}

.unpublished {
  background-color: #f44336;
}

.status-btn {
  padding: 6px 12px;
  border: none;
  border-radius: 6px;
  background-color: #007bff;
  color: #fff;
  font-weight: 500;
  cursor: pointer;
  transition: background-color 0.2s, transform 0.2s;
}

.status-btn:hover {
  background-color: #0056b3;
  transform: scale(1.05);
}

.no-loans {
  text-align: center;
  margin-top: 20px;
  font-size: 1.1rem;
  color: #666;
}

@media (max-width: 600px) {
  .loan-table thead {
    display: none;
  }
  .loan-table tbody tr {
    display: block;
    margin-bottom: 15px;
    border: 1px solid #ccc;
    border-radius: 10px;
    padding: 10px;
    background-color: #f9f9f9;
  }
  .loan-table tbody td {
    display: flex;
    justify-content: space-between;
    padding: 5px 10px;
    border: none;
  }
  .loan-table tbody td::before {
    content: attr(data-label);
    font-weight: 600;
  }
  .status-btn {
    width: 100%;
    margin-top: 5px;
  }
}
</style>
