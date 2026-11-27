
/* =====================================================
   index.js - ABM de fotografias y geolocalizacion
   ===================================================== */

var fotoPendiente = null;
var obteniendoFoto = false;
var guardandoFoto = false;

document.addEventListener('deviceready', onDeviceReady, false);

function onDeviceReady() {

    console.log('Cordova listo');

   document.getElementById('btn-guardar-foto')
    .addEventListener('click', function(event) {

        event.preventDefault();

        guardarFotoServidor();

    });

    limpiarFotoPendiente();

    document.getElementById('lista').innerHTML = '';
}

// ===================== CAPTURAR IMAGEN =====================

function capturarImagen(origen, alCompletar, alError) {

    if (!tokenSesion || obteniendoFoto) return;

    obteniendoFoto = true;

    const sesionCaptura = tokenSesion;

    function finalizarError(error) {

        obteniendoFoto = false;

        if (tokenSesion === sesionCaptura) {
            alError(error);
        }
    }

    navigator.camera.getPicture(

        function(imageData) {

            if (tokenSesion !== sesionCaptura) {
                obteniendoFoto = false;
                return;
            }

            const imagenSrc = imageData.startsWith('data:image')
                ? imageData
                : 'data:image/jpeg;base64,' + imageData;

            navigator.geolocation.getCurrentPosition(

                function(position) {

                    obteniendoFoto = false;

                    if (tokenSesion !== sesionCaptura) return;

                    alCompletar({
                        uri: imagenSrc,
                        lat: position.coords.latitude,
                        lng: position.coords.longitude
                    });
                },

                function(error) {

                    finalizarError(
                        'No se pudo obtener la ubicacion: ' +
                        error.message
                    );
                },

                {
                    enableHighAccuracy: true,
                    timeout: 15000,
                    maximumAge: 0
                }
            );
        },

        finalizarError,

        {
            quality: 70,
            targetWidth: 1600,
            targetHeight: 1600,

            destinationType: Camera.DestinationType.DATA_URL,

            sourceType: origen === 'camara'
                ? Camera.PictureSourceType.CAMERA
                : Camera.PictureSourceType.PHOTOLIBRARY,

            encodingType: Camera.EncodingType.JPEG,
            correctOrientation: true,
            saveToPhotoAlbum: false
        }
    );
}

// ===================== NUEVA FOTO =====================

function takePicture() {

    prepararFotoNueva('camara');
}

function openGallery() {

    prepararFotoNueva('galeria');
}

function prepararFotoNueva(origen) {

    if (!tokenSesion || obteniendoFoto || guardandoFoto) return;

    const estado = document.getElementById('estado');

    estado.textContent = 'Obteniendo fotografia y ubicacion...';

    capturarImagen(

        origen,

        function(foto) {

            fotoPendiente = foto;

            const preview = document.getElementById('preview');

            preview.src = foto.uri;
            preview.style.display = 'block';

            estado.textContent =
                'Ubicacion obtenida: ' +
                foto.lat.toFixed(6) + ', ' +
                foto.lng.toFixed(6);
        },

        function(error) {

            estado.textContent = 'Captura no completada: ' + error;
        }
    );
}

// ===================== GUARDAR FOTO =====================

async function guardarFotoServidor() {

    if (guardandoFoto || obteniendoFoto) return;

    const producto = document.getElementById('producto-select').value;

    const observacion = document
        .getElementById('foto-observacion').value.trim();

    const mensaje = document.getElementById('guardar-msg');
    const boton = document.getElementById('btn-guardar-foto');

    if (!tokenSesion) {

        mensaje.textContent = 'Debes iniciar sesion';
        return;
    }

    if (!producto) {

        mensaje.textContent = 'Selecciona una prenda';
        return;
    }

    if (!fotoPendiente) {

        mensaje.textContent = 'Selecciona una foto con ubicacion GPS';
        return;
    }

    guardandoFoto = true;
    boton.disabled = true;

    const sesionGuardado = tokenSesion;

    mensaje.textContent = 'Guardando fotografia...';

    try {

        const respuesta = await fetch(API_URL + '/fotos', {

            method: 'POST',

            headers: {
                'Content-Type': 'application/json',
                'Authorization': 'Bearer ' + sesionGuardado
            },

            body: JSON.stringify({

                cod_pro: producto,
                foto: fotoPendiente.uri,
                latitud: fotoPendiente.lat,
                longitud: fotoPendiente.lng,
                observacion: observacion

            })
        });

        const datos = await respuesta.json();

        if (!respuesta.ok || !datos.success) {
            throw new Error(datos.mensaje);
        }

        if (tokenSesion !== sesionGuardado) return;

        limpiarFotoPendiente();

        mensaje.textContent =
            'Foto guardada correctamente. Codigo: ' +
            datos.cod_foto;

        await cargarFotosServidor();

    } catch (error) {

        if (tokenSesion === sesionGuardado) {
            mensaje.textContent = 'Error: ' + error.message;
        }

    } finally {

        guardandoFoto = false;
        boton.disabled = false;
    }
}

// ===================== LIMPIAR FOTO =====================

function limpiarFotoPendiente() {

    fotoPendiente = null;

    const preview = document.getElementById('preview');

    preview.removeAttribute('src');
    preview.style.display = 'none';

    document.getElementById('foto-observacion').value = '';
    document.getElementById('estado').textContent = '';
    document.getElementById('guardar-msg').textContent = '';
}

// ===================== CONSULTAR FOTOS =====================

async function cargarFotosServidor() {

    const contenedor = document.getElementById('lista');
    const sesionConsulta = tokenSesion;

    if (!sesionConsulta) return;

    contenedor.textContent = 'Cargando fotografias...';

    try {

        const respuesta = await fetch(API_URL + '/fotos', {

            headers: {
                'Authorization': 'Bearer ' + sesionConsulta
            }
        });

        const datos = await respuesta.json();

        if (!respuesta.ok) {
            throw new Error(datos.mensaje);
        }

        if (tokenSesion !== sesionConsulta) return;

        contenedor.innerHTML = '';

        const titulo = document.createElement('h3');

        titulo.textContent =
            'Fotografias guardadas (' + datos.length + ')';

        contenedor.appendChild(titulo);

        if (datos.length === 0) {

            const texto = document.createElement('p');

            texto.textContent = 'No hay fotografias registradas';

            contenedor.appendChild(texto);

            return;
        }

        datos.forEach(foto => {

            const tarjeta = document.createElement('div');

            tarjeta.style.border = '1px solid #ccc';
            tarjeta.style.padding = '12px';
            tarjeta.style.marginBottom = '15px';
            tarjeta.style.borderRadius = '8px';

            const imagen = document.createElement('img');

            imagen.src = foto.FOTO;
            imagen.style.width = '100%';
            imagen.style.maxWidth = '300px';
            imagen.alt = foto.PRODUCTO;

            tarjeta.appendChild(imagen);

            const campos = [

                'Codigo: ' + foto.COD_FOTO,

                'Producto: ' + foto.PRODUCTO,

                'Empleado: ' + foto.USUARIO,

                'Fecha: ' +
                    new Date(foto.FECHA).toLocaleString(),

                'Observacion: ' +
                    (foto.OBSERVACION || 'Sin observacion'),

                'Coordenadas: ' +
                    foto.LATITUD + ', ' + foto.LONGITUD
            ];

            campos.forEach(campo => {

                const texto = document.createElement('p');

                texto.textContent = campo;

                tarjeta.appendChild(texto);
            });

            // Boton mapa

            const mapa = document.createElement('button');

            mapa.textContent = 'Ver en mapa';

            mapa.addEventListener('click', () => {

                const url = 'https://www.google.com/maps?q=' +
                    foto.LATITUD + ',' + foto.LONGITUD;

                window.open(url, '_system');
            });

            tarjeta.appendChild(mapa);

            // Boton editar

            const editar = document.createElement('button');

            editar.textContent = 'Editar';
            editar.style.marginLeft = '5px';

            editar.addEventListener('click', () => {

                editarFotoServidor(foto);
            });

            tarjeta.appendChild(editar);

            // Boton eliminar

            const eliminar = document.createElement('button');

            eliminar.textContent = 'Eliminar';
            eliminar.style.marginLeft = '5px';
            eliminar.style.backgroundColor = '#c62828';
            eliminar.style.color = 'white';

            eliminar.addEventListener('click', () => {

                eliminarFotoServidor(foto.COD_FOTO);
            });

            tarjeta.appendChild(eliminar);

            contenedor.appendChild(tarjeta);
        });

    } catch (error) {

        if (tokenSesion === sesionConsulta) {

            contenedor.textContent =
                'Error al cargar fotografias: ' + error.message;
        }
    }
}

// ===================== EDITAR Y REEMPLAZAR FOTO =====================

function editarFotoServidor(foto) {

    if (!tokenSesion || obteniendoFoto || guardandoFoto) return;

    const sesionEdicion = tokenSesion;

    let nuevaFoto = null;

    const anterior = document.getElementById('form-editar');

    if (anterior) anterior.remove();

    const formulario = document.createElement('div');

    formulario.id = 'form-editar';

    formulario.style.padding = '15px';
    formulario.style.border = '1px solid #ccc';
    formulario.style.borderRadius = '8px';
    formulario.style.marginBottom = '15px';

    const titulo = document.createElement('h3');

    titulo.textContent = 'Editar fotografia #' + foto.COD_FOTO;

    // Selector de producto

    const selector = document
        .getElementById('producto-select')
        .cloneNode(true);

    selector.removeAttribute('id');

    selector.value = foto.COD_PRO;

    // Observacion

    const observacion = document.createElement('textarea');

    observacion.value = foto.OBSERVACION || '';
    observacion.maxLength = 250;
    observacion.placeholder = 'Observacion';
    observacion.style.width = '100%';

    // Vista previa

    const preview = document.createElement('img');

    preview.src = foto.FOTO;
    preview.style.width = '100%';
    preview.style.maxWidth = '300px';
    preview.style.display = 'block';
    preview.style.margin = '10px 0';

    // Estado de la edicion

    const estado = document.createElement('p');

    estado.textContent = 'Fotografia original';

    // Botones

    const camara = document.createElement('button');
    camara.textContent = 'Tomar nueva foto';

    const galeria = document.createElement('button');
    galeria.textContent = 'Elegir de galeria';

    const restaurar = document.createElement('button');
    restaurar.textContent = 'Conservar foto original';

    const guardar = document.createElement('button');
    guardar.textContent = 'Guardar cambios';

    const cancelar = document.createElement('button');
    cancelar.textContent = 'Cancelar';

    function bloquearBotones(bloquear) {

        camara.disabled = bloquear;
        galeria.disabled = bloquear;
        restaurar.disabled = bloquear;
        guardar.disabled = bloquear;
        cancelar.disabled = bloquear;
    }

    function sigueEditando() {

        return (
            tokenSesion === sesionEdicion &&
            formulario.isConnected
        );
    }

    // Capturar fotografia de reemplazo

    function reemplazarImagen(origen) {

        if (
            !sigueEditando() ||
            obteniendoFoto ||
            guardandoFoto
        ) return;

        bloquearBotones(true);

        estado.textContent =
            'Obteniendo nueva fotografia y ubicacion...';

        capturarImagen(

            origen,

            function(resultado) {

                if (!sigueEditando()) return;

                nuevaFoto = resultado;

                preview.src = resultado.uri;

                estado.textContent =
                    'Nueva fotografia preparada. GPS: ' +
                    resultado.lat.toFixed(6) + ', ' +
                    resultado.lng.toFixed(6);

                bloquearBotones(false);
            },

            function(error) {

                if (!sigueEditando()) return;

                estado.textContent =
                    'Captura no completada: ' + error;

                bloquearBotones(false);
            }
        );
    }

    camara.addEventListener('click', () => {

        reemplazarImagen('camara');
    });

    galeria.addEventListener('click', () => {

        reemplazarImagen('galeria');
    });

    // Recuperar imagen original antes de guardar

    restaurar.addEventListener('click', () => {

        nuevaFoto = null;

        preview.src = foto.FOTO;

        estado.textContent = 'Fotografia original';
    });

    // Cancelar edicion

    cancelar.addEventListener('click', () => {

        formulario.remove();
    });

    // Guardar modificaciones

    guardar.addEventListener('click', async () => {

        if (
            !sigueEditando() ||
            obteniendoFoto ||
            guardandoFoto
        ) return;

        if (!selector.value) {

            estado.textContent = 'Selecciona una prenda';
            return;
        }

        const cambios = {

            cod_pro: selector.value,

            observacion: observacion.value.trim()
        };

        if (nuevaFoto) {

            cambios.foto = nuevaFoto.uri;
            cambios.latitud = nuevaFoto.lat;
            cambios.longitud = nuevaFoto.lng;
        }

        guardandoFoto = true;

        bloquearBotones(true);

        estado.textContent = 'Guardando cambios...';

        try {

            const respuesta = await fetch(

                API_URL + '/fotos/' + foto.COD_FOTO,

                {
                    method: 'PUT',

                    headers: {
                        'Content-Type': 'application/json',
                        'Authorization': 'Bearer ' + sesionEdicion
                    },

                    body: JSON.stringify(cambios)
                }
            );

            const datos = await respuesta.json();

            if (!respuesta.ok || !datos.success) {

                throw new Error(datos.mensaje);
            }

            if (tokenSesion !== sesionEdicion) return;

            alert(datos.mensaje);

            await cargarFotosServidor();

        } catch (error) {

            if (sigueEditando()) {

                estado.textContent =
                    'Error: ' + error.message;
            }

        } finally {

            guardandoFoto = false;

            bloquearBotones(false);
        }
    });

    // Construir formulario

    formulario.appendChild(titulo);
    formulario.appendChild(selector);
    formulario.appendChild(observacion);
    formulario.appendChild(preview);
    formulario.appendChild(estado);
    formulario.appendChild(camara);
    formulario.appendChild(galeria);
    formulario.appendChild(restaurar);
    formulario.appendChild(document.createElement('hr'));
    formulario.appendChild(guardar);
    formulario.appendChild(cancelar);

    document.getElementById('lista').prepend(formulario);

    formulario.scrollIntoView();
}

// ===================== ELIMINAR FOTO =====================

async function eliminarFotoServidor(id) {

    if (!tokenSesion || guardandoFoto || obteniendoFoto) return;

    const sesionEliminacion = tokenSesion;

    if (!confirm('¿Seguro que queres eliminar esta fotografia?')) {

        return;
    }

    guardandoFoto = true;

    try {

        const respuesta = await fetch(

            API_URL + '/fotos/' + id,

            {
                method: 'DELETE',

                headers: {
                    'Authorization': 'Bearer ' + sesionEliminacion
                }
            }
        );

        const datos = await respuesta.json();

        if (!respuesta.ok || !datos.success) {

            throw new Error(datos.mensaje);
        }

        if (tokenSesion !== sesionEliminacion) return;

        alert('Fotografia eliminada correctamente');

        await cargarFotosServidor();

    } catch (error) {

        if (tokenSesion === sesionEliminacion) {

            alert('Error: ' + error.message);
        }

    } finally {

        guardandoFoto = false;
    }
}
