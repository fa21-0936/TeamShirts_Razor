function mostrarAvisoCarrito() {

    console.log("Usuario revisando el carrito.");

}
function actualizarMensajeCarrito(cantidad) {

    let mensaje = document.getElementById("mensajeCarrito");

    if (mensaje == null) {
        return;
    }

    if (cantidad == 1) {

        mensaje.innerHTML =
            "Tienes un producto listo para comprar.";

    }
    else if (cantidad > 1) {

        mensaje.innerHTML =
            "Tienes varios productos listos para comprar.";

    }

}

function activarModoOscuro() {

    document.body.classList.add("modo-oscuro");

    localStorage.setItem("tema", "oscuro");

}

function activarModoClaro() {

    document.body.classList.remove("modo-oscuro");

    localStorage.setItem("tema", "claro");

}

window.onload = function () {


    let tema = localStorage.getItem("tema");


    if (tema === "oscuro") {

        activarModoOscuro();

    }

};