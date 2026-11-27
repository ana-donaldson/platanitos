
/* =====================================================
   app.js - Login, sesiones y productos de Platanitos
   ===================================================== */

const API_URL = "http://192.168.0.13:3000";

const $ = id => document.getElementById(id);

let empleadoActual = null;
let tokenSesion = null;

// ===================== PANTALLAS =====================

function show(name) {

    document.querySelectorAll(".screen").forEach(s => {
        s.classList.add("hidden");
    });

    $("screen-" + name).classList.remove("hidden");
}

function setMsg(id, text) {
    $(id).textContent = text || "";
}

// ===================== INICIO DE SESION =====================

$("btn-login").addEventListener("click", async () => {

    const usuario = $("login-usuario").value.trim();
    const password = $("login-password").value;
    const boton = $("btn-login");

    setMsg("login-msg", "");

    if (!usuario || !password) {
        setMsg("login-msg", "Complete todos los campos");
        return;
    }

    boton.disabled = true;

    try {

        const respuesta = await fetch(API_URL + "/login", {

            method: "POST",

            headers: {
                "Content-Type": "application/json"
            },

            body: JSON.stringify({
                usuario: usuario,
                password: password
            })

        });

        const datos = await respuesta.json();

        if (!respuesta.ok || !datos.success) {
            throw new Error(
                datos.mensaje || "Error de inicio de sesion"
            );
        }

        if (!datos.token) {
            throw new Error("La API no devolvio una sesion");
        }

        empleadoActual = datos.empleado;
        tokenSesion = datos.token;

        $("home-nombre").textContent =
            empleadoActual.USUARIO;

        $("login-password").value = "";

       show("home");

await cargarProductos();
await cargarFotosServidor();

    } catch (error) {

        setMsg("login-msg", error.message);

    } finally {

        boton.disabled = false;
    }
});

// ===================== CARGAR PRODUCTOS =====================

async function cargarProductos() {

    const selector = $("producto-select");

    selector.innerHTML =
        '<option value="">Seleccione un producto</option>';

    setMsg("productos-msg", "Cargando productos...");

    try {

        const respuesta = await fetch(API_URL + "/productos", {
            headers: {
                "Authorization": "Bearer " + tokenSesion
            }
        });

        if (!respuesta.ok) {
            throw new Error("Error al consultar productos");
        }

        const productos = await respuesta.json();

        productos.forEach(producto => {

            const opcion = document.createElement("option");

            opcion.value = producto.COD_PRO;
            opcion.textContent = producto.PRODUCTO;

            selector.appendChild(opcion);
        });

        setMsg(
            "productos-msg",
            productos.length + " productos disponibles"
        );

    } catch (error) {

        setMsg("productos-msg", error.message);
    }
}

// ===================== CERRAR SESION =====================

$("btn-logout").addEventListener("click", async () => {

    const boton = $("btn-logout");

    boton.disabled = true;

    try {

        if (tokenSesion) {

            await fetch(API_URL + "/logout", {

                method: "POST",

                headers: {
                    "Authorization": "Bearer " + tokenSesion
                }

            });
        }

    } catch (error) {

        console.error(error);

   } finally {

    empleadoActual = null;
    tokenSesion = null;

    limpiarFotoPendiente();
    $("lista").innerHTML = "";

    $("login-usuario").value = "";
        $("login-password").value = "";
        $("home-nombre").textContent = "";

        $("producto-select").innerHTML =
            '<option value="">Seleccione un producto</option>';

        setMsg("login-msg", "");
        setMsg("productos-msg", "");

        show("login");

        boton.disabled = false;
    }
});

// ===================== INICIO DE CORDOVA =====================

document.addEventListener("deviceready", () => {

    show("login");

}, false);
