import { ref, watch, onMounted } from "vue";
import { getLoans, addLoan, toggleStatus } from "@/api/loanService";

export function useLoans() {
    const loans = ref([]);
    const loading = ref(false);
    const filters = ref({
        status: "all",
        minAmount: "",
        maxAmount: "",
        minTerm: "",
        maxTerm: "",
    });

    const fetchLoans = async () => {
        loading.value = true;
        try {
            const params = {};
            if (filters.value.status === "published") params.status = 0;
            else if (filters.value.status === "unpublished") params.status = 1;
            if (filters.value.minAmount) params.minAmount = filters.value.minAmount;
            if (filters.value.maxAmount) params.maxAmount = filters.value.maxAmount;
            if (filters.value.minTerm) params.minTerm = filters.value.minTerm;
            if (filters.value.maxTerm) params.maxTerm = filters.value.maxTerm;

            const response = await getLoans(params);
            loans.value = response.data.map((loan) => ({
                ...loan,
                statusText: loan.status === 0 ? "Опубликован" : "Не опубликован",
            }));
        } catch (err) {
            console.error("Ошибка при загрузке заявок:", err);
        } finally {
            loading.value = false;
        }
    };

    const toggleLoanStatus = async (loan) => {
        try {
            const response = await toggleStatus(loan.number);
            const updated = response.data;
            loan.status = updated.status;
            loan.statusText =
                updated.status === 0 ? "Опубликован" : "Не опубликован";
        } catch (err) {
            console.error("Ошибка при обновлении статуса:", err);
        }
    };

    onMounted(fetchLoans);
    watch(filters, fetchLoans, { deep: true });

    return { loans, loading, filters, fetchLoans, toggleLoanStatus };
}

export function useCreateLoan() {
    const number = ref("");
    const amount = ref("");
    const termValue = ref("");
    const interestValue = ref("");
    const errors = ref([]);
    const message = ref("");

    const createLoan = async () => {
        errors.value = [];
        message.value = "";

        if (!number.value) errors.value.push("Номер заявки обязателен.");
        if (!amount.value || parseFloat(amount.value) <= 0)
            errors.value.push("Сумма должна быть больше 0.");
        if (!termValue.value || parseInt(termValue.value) <= 0)
            errors.value.push("Срок займа должен быть больше 0.");
        if (!interestValue.value || parseFloat(interestValue.value) <= 0)
            errors.value.push("Процентная ставка должна быть больше 0.");

        if (errors.value.length) return;

        try {
            await addLoan({
                number: number.value,
                amount: parseFloat(amount.value),
                termValue: parseInt(termValue.value),
                interestRate: parseFloat(interestValue.value),
            });

            message.value = "Заявка успешно создана!";
            number.value = "";
            amount.value = "";
            termValue.value = "";
            interestValue.value = "";
        } catch (err) {
            if (err.response?.status === 409)
                errors.value.push("Заявка с таким номером уже существует.");
            else errors.value.push("Ошибка при создании заявки.");
        }
    };

    return { number, amount, termValue, interestValue, errors, message, createLoan };
}
