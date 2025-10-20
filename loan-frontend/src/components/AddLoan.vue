<script setup>
import { useCreateLoan } from "@/composables/useLoans";

const {
  number,
  amount,
  termValue,
  interestValue,
  errors,
  message,
  createLoan
} = useCreateLoan();
</script>

<template>
  <div class="form-container">
    <h1>Создать новую заявку</h1>

    <div v-if="errors.length" class="error">
      <ul>
        <li v-for="(err, idx) in errors" :key="idx">{{ err }}</li>
      </ul>
    </div>

    <div v-if="message" class="message">{{ message }}</div>

    <div class="form-field">
      <label>Номер заявки</label>
      <input type="text" v-model="number" placeholder="LOAN-XXXX" />
    </div>

    <div class="form-field">
      <label>Сумма</label>
      <input type="number" v-model="amount" step="0.01" placeholder="100.00" />
    </div>

    <div class="form-field">
      <label>Срок займа (дней)</label>
      <input type="number" v-model="termValue" placeholder="7" />
    </div>

    <div class="form-field">
      <label>Процентная ставка (%)</label>
      <input type="number" v-model="interestValue" step="0.01" placeholder="0.01" />
    </div>

    <button class="create-btn" @click="createLoan">Создать заявку</button>
  </div>
</template>

<style scoped>
.form-container {
  max-width: 500px;
  margin: 40px auto;
  padding: 20px;
  background: #f7f7fc;
  border-radius: 12px;
  box-shadow: 0 4px 12px rgba(0,0,0,0.1);
  font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
}

h1 {
  text-align: center;
  margin-bottom: 20px;
  color: #333;
}

.form-field {
  display: flex;
  flex-direction: column;
  margin-bottom: 15px;
}

label {
  margin-bottom: 5px;
  font-weight: 500;
}

input {
  padding: 8px 12px;
  border-radius: 6px;
  border: 1px solid #ccc;
  font-size: 1rem;
}

input:focus {
  outline: none;
  border-color: #007bff;
  box-shadow: 0 0 5px rgba(0,123,255,0.5);
}

.create-btn {
  width: 100%;
  padding: 10px;
  background-color: #007bff;
  color: #fff;
  font-weight: 600;
  border: none;
  border-radius: 8px;
  cursor: pointer;
  transition: background-color 0.2s, transform 0.1s;
}

.create-btn:hover {
  background-color: #0056b3;
  transform: scale(1.02);
}

.error {
  color: #ff4d4f;
  margin-bottom: 10px;
  text-align: left;
  font-weight: 500;
}

.message {
  color: #4caf50;
  margin-bottom: 10px;
  text-align: center;
  font-weight: 500;
}
</style>
