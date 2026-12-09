function verPago(boton) {

    const datos = boton.dataset;
    const detalle = document.createElement("div");

    detalle.style.textAlign = "left";

    const campos = [
        ["Cliente", datos.cliente],
        ["Concepto", datos.concepto],
        ["Fecha", datos.fecha],
        ["Monto", "₡" + datos.monto],
        ["Método", datos.metodo],
        ["Estado", datos.estado],
        ["Referencia", datos.referencia || "Sin referencia"],
        ["Observación", datos.observacion || "Sin observaciones"]
    ];

    campos.forEach(([nombre, valor]) => {

        const parrafo = document.createElement("p");
        const etiqueta = document.createElement("strong");

        etiqueta.textContent = nombre + ": ";

        parrafo.appendChild(etiqueta);
        parrafo.appendChild(document.createTextNode(valor));
        detalle.appendChild(parrafo);

    });

    window.Swal.fire({
        icon: "info",
        title: "Pago #" + datos.id,
        html: detalle,
        confirmButtonColor: "#105957",
        confirmButtonText: "Cerrar"
    });
}


function actualizarMontoManual() {

    const selector =
        document.getElementById("membresiaPagoManual");

    const plan =
        document.getElementById("planPagoManual");

    const monto =
        document.getElementById("montoPagoManual");

    if (!selector || !plan || !monto) return;

    const opcion = selector.options[selector.selectedIndex];

    if (!opcion) return;

    plan.textContent =
        opcion.dataset.plan || "Sin seleccionar";

    monto.textContent =
        "₡" + (opcion.dataset.monto || "0,00");
}


function actualizarReferenciaManual() {

    const metodo =
        document.getElementById("metodoPagoManual");

    const referencia =
        document.getElementById("referenciaPagoManual");

    const etiqueta =
        document.getElementById("labelReferenciaManual");

    if (!metodo || !referencia || !etiqueta) return;

    referencia.required = metodo.value !== "EFECTIVO";

    etiqueta.textContent = metodo.value === "EFECTIVO"
        ? "Referencia (opcional)"
        : "Referencia (obligatoria)";
}