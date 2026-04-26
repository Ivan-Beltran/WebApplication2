function mostrarAlerta(mensaje, tipo, redirigir) {
    const anterior = document.getElementById("alerta-global");
    if (anterior) anterior.remove();

    const alerta = document.createElement("div");
    alerta.id = "alerta-global";
    alerta.className = `alert alert-${tipo} alert-dismissible fade show`;
    alerta.role = "alert";
    alerta.style.cssText = `
        position: fixed;
        top: 20px;
        left: 50%;
        transform: translateX(-50%);
        z-index: 9999;
        min-width: 380px;
        max-width: 600px;
        box-shadow: 0 4px 20px rgba(0,0,0,0.3);
        border-radius: 12px;
        text-align: center;
    `;
    alerta.innerHTML = `
        <strong>${mensaje}</strong>
        ${redirigir ? `<br><a href="${redirigir}" class="btn btn-sm btn-warning mt-2">Iniciar Sesión</a>` : ""}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;

    document.body.appendChild(alerta);

    if (!redirigir) {
        setTimeout(() => alerta.remove(), 6000);
    }
}

document.addEventListener("DOMContentLoaded", function () {

    document.querySelectorAll(".paypal-button-container").forEach(function (container) {

        const gameId = container.getAttribute("data-id");
        const price = container.getAttribute("data-price");

        const paypalButtons = window.paypal.Buttons({

            style: {
                shape: "rect",
                layout: "vertical",
                color: "gold",
                label: "paypal",
            },

            async createOrder() {
                const response = await fetch("/api/orders", {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify({ gameId: parseInt(gameId) })
                });

                const order = await response.json();
                console.log("RESPUESTA BACKEND:", order);
                return order.id;
            },

            async onApprove(data) {
                const response = await fetch(`/api/orders/${data.orderID}/capture`, {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify({ gameId: parseInt(gameId) })
                });

                if (response.status === 401) {
                    mostrarAlerta("⚠️ Debés iniciar sesión para completar tu compra.", "warning", "/Account/Login");
                    return;
                }

                if (!response.ok) {
                    mostrarAlerta("❌ Ocurrió un error al procesar el pago.", "danger", null);
                    return;
                }

                const result = await response.json();
                mostrarAlerta(`✅ Pago completado con éxito. Transacción: ${result.id}`, "success", null);
            }
        });

        paypalButtons.render(container);
    });

});