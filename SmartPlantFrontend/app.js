const app = Vue.createApp({

    data() {
        return {
            apiUrl: "https://localhost:7205/api/SensorData/latest",
            reading: null,
            loading: true,
            error: null
        };
    },

    methods: {

        async getLatestReading() {

            this.loading = true;
            this.error = null;

            try {
                const response = await axios.get(this.apiUrl);

                this.reading = response.data;

            } catch (error) {

                this.reading = null;

                if (error.response?.status === 404) {
                    this.error = "Der findes endnu ingen jordfugtighedsmålinger.";
                } else {
                    this.error = "Kunne ikke hente jordfugtighedsmålingen.";
                }

            } finally {
                this.loading = false;
            }
        },

        formatDate(date) {
            return new Date(date).toLocaleString("da-DK");
        }
    },

    mounted() {
        this.getLatestReading();
    }

});

app.mount("#app");