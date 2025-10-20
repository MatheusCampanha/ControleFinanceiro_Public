window.renderCategoryChart = (labels, values) => {
    setTimeout(() => {
        const canvas = document.getElementById("categoryChart");
        if (!canvas) return;

        const ctx = canvas.getContext("2d");

        if (window.categoryChartInstance) {
            window.categoryChartInstance.destroy();
        }

        const isMobile = window.innerWidth <= 768;

        // Cores em degradê ou alternância entre tons de laranja
        const barColors = [
            "#ea580c", // laranja escuro
            "#fb923c", // laranja claro
            "#fdba74", // laranja pastel
        ];

        const colors = labels.map((_, i) => barColors[i % barColors.length]);

        window.categoryChartInstance = new Chart(ctx, {
            type: "bar",
            data: {
                labels: labels,
                datasets: [{
                    label: "Gastos por Categoria",
                    data: values,
                    backgroundColor: colors,
                    barThickness: isMobile ? Math.min(20, canvas.offsetWidth / labels.length - 4) : 'flex'
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        backgroundColor: "#2d2a2a", // fundo escuro
                        titleColor: "#f8fafc",       // texto claro
                        bodyColor: "#f8fafc"
                    }
                },
                scales: {
                    x: {
                        ticks: {
                            color: "#f8fafc", // texto claro
                            maxRotation: isMobile ? 30 : 45,
                            minRotation: isMobile ? 30 : 45,
                            font: {
                                size: isMobile ? 10 : 12
                            }
                        },
                        grid: {
                            color: "#3f3a3a" // cinza escuro
                        }
                    },
                    y: {
                        ticks: {
                            color: "#f8fafc",
                            font: {
                                size: isMobile ? 10 : 12
                            }
                        },
                        grid: {
                            color: "#3f3a3a"
                        }
                    }
                }
            }
        });
    }, 50);
};