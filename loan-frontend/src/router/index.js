import { createRouter, createWebHistory } from 'vue-router';
import LoanList from '@/components/LoanList.vue';
import AddLoan from "@/components/AddLoan.vue";

const routes = [
    { path: '/loans', name: 'LoanListPage', component: LoanList },
    { path: '/add-loan', name: 'AddLoanPage', component: AddLoan },
    { path: '/', redirect: '/loans' }
];

const router = createRouter({
    history: createWebHistory(),
    routes,
});

export default router;
