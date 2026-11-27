
/* =====================================================
   server.js - API REST de Platanitos
   ===================================================== */

const express = require("express");
const cors = require("cors");
const crypto = require("crypto");

const { sql, poolPromise } = require("./database");

const app = express();
const PORT = 3000;
const sesiones = new Map();

// ===================== CONFIGURACION =====================

app.use(cors({
    origin: [
        "https://localhost",
        "http://localhost"
    ]
}));

app.use(express.json({ limit: "15mb" }));

app.use((req, res, next) => {
    console.log(req.method, req.url);
    next();
});

// ===================== VALIDAR SESION =====================

async function verificarSesion(req, res, next) {

    const authorization = req.headers.authorization || "";

    const token = authorization.startsWith("Bearer ")
        ? authorization.slice(7)
        : "";

    const sesion = sesiones.get(token);

    if (!sesion || sesion.vencimiento < Date.now()) {

        sesiones.delete(token);

        return res.status(401).json({
            success: false,
            mensaje: "Sesion invalida o vencida"
        });
    }

    try {

        const pool = await poolPromise;

        const resultado = await pool.request()
            .input("cod_emp", sql.Char(5), sesion.COD_EMP)
            .query(`
                SELECT COD_EMP
                FROM dbo.EMPLEADOS
                WHERE COD_EMP = @cod_emp
                AND ESTADO = 'A'
            `);

        if (resultado.recordset.length === 0) {

            sesiones.delete(token);

            return res.status(401).json({
                success: false,
                mensaje: "Empleado inactivo"
            });
        }

        req.empleado = sesion;
        next();

    } catch (error) {

        next(error);
    }
}

// ===================== VALIDACIONES =====================

function validarImagen(foto) {

    if (
        typeof foto !== "string" ||
        !/^data:image\/jpeg;base64,[A-Za-z0-9+/]+={0,2}$/.test(foto)
    ) {
        return null;
    }

    const imagen = Buffer.from(
        foto.replace(/^data:image\/jpeg;base64,/, ""),
        "base64"
    );

    if (
        imagen.length < 3 ||
        imagen.length > 10 * 1024 * 1024 ||
        imagen[0] !== 255 ||
        imagen[1] !== 216 ||
        imagen[2] !== 255
    ) {
        return null;
    }

    return imagen;
}

function validarCoordenadas(latitud, longitud) {

    return (
        Number.isFinite(latitud) &&
        Number.isFinite(longitud) &&
        latitud >= -90 &&
        latitud <= 90 &&
        longitud >= -180 &&
        longitud <= 180
    );
}

function validarProducto(codigo) {

    return (
        typeof codigo === "string" &&
        codigo.trim().length > 0 &&
        codigo.length <= 5
    );
}

function validarId(id) {

    return (
        Number.isInteger(id) &&
        id > 0 &&
        id <= 2147483647
    );
}

// ===================== ESTADO API =====================

app.get("/", (req, res) => {

    res.json({
        sistema: "Platanitos",
        estado: "API funcionando correctamente"
    });
});

// ===================== CONEXION =====================

app.get("/conexion", async (req, res) => {

    try {

        const pool = await poolPromise;

        const resultado = await pool.request()
            .query("SELECT DB_NAME() AS BaseDeDatos");

        res.json({
            conectado: true,
            baseDeDatos: resultado.recordset[0].BaseDeDatos
        });

    } catch (error) {

        console.error(error);

        res.status(500).json({
            conectado: false,
            mensaje: "Error de conexion con SQL Server"
        });
    }
});

// ===================== LOGIN =====================

app.post("/login", async (req, res) => {

    try {

        const { usuario, password } = req.body;

        if (
            typeof usuario !== "string" ||
            typeof password !== "string" ||
            !usuario.trim() ||
            !password ||
            usuario.length > 50 ||
            password.length > 50
        ) {
            return res.status(400).json({
                success: false,
                mensaje: "Usuario o contraseña invalidos"
            });
        }

        const pool = await poolPromise;

        const resultado = await pool.request()

            .input("usuario", sql.VarChar(50), usuario.trim())
            .input("password", sql.VarChar(50), password)

            .query(`
                SELECT COD_EMP, USUARIO
                FROM dbo.EMPLEADOS
                WHERE USUARIO = @usuario
                AND PASS = @password
                AND ESTADO = 'A'
            `);

        if (resultado.recordset.length === 0) {

            return res.status(401).json({
                success: false,
                mensaje: "Usuario o contraseña incorrectos"
            });
        }

        const empleado = resultado.recordset[0];

        for (const [clave, sesion] of sesiones) {

            if (sesion.vencimiento < Date.now()) {
                sesiones.delete(clave);
            }
        }

        const token = crypto.randomBytes(32).toString("hex");

        sesiones.set(token, {
            COD_EMP: empleado.COD_EMP,
            vencimiento: Date.now() + 8 * 60 * 60 * 1000
        });

        res.json({
            success: true,
            mensaje: "Inicio de sesion correcto",
            empleado: empleado,
            token: token
        });

    } catch (error) {

        console.error(error);

        res.status(500).json({
            success: false,
            mensaje: "Error interno del servidor"
        });
    }
});

// ===================== LOGOUT =====================

app.post("/logout", verificarSesion, (req, res) => {

    const token = req.headers.authorization.slice(7);

    sesiones.delete(token);

    res.json({
        success: true,
        mensaje: "Sesion cerrada correctamente"
    });
});

// ===================== PRODUCTOS =====================

app.get("/productos", verificarSesion, async (req, res) => {

    try {

        const pool = await poolPromise;

        const resultado = await pool.request()
            .query(`
                SELECT
                    COD_PRO,
                    PRODUCTO,
                    PRECIO,
                    STOCK,
                    ESTADO
                FROM dbo.PRODUCTOS
                ORDER BY PRODUCTO
            `);

        res.json(resultado.recordset);

    } catch (error) {

        console.error(error);

        res.status(500).json({
            mensaje: "Error al consultar productos"
        });
    }
});

// ===================== GUARDAR FOTO =====================

app.post("/fotos", verificarSesion, async (req, res) => {

    try {

        const {
            cod_pro,
            foto,
            latitud,
            longitud,
            observacion
        } = req.body;

        const imagen = validarImagen(foto);

        if (
            !validarProducto(cod_pro) ||
            !imagen ||
            !validarCoordenadas(latitud, longitud) ||
            (
                observacion != null &&
                (
                    typeof observacion !== "string" ||
                    observacion.length > 250
                )
            )
        ) {

            return res.status(400).json({
                success: false,
                mensaje: "Datos o imagen invalidos"
            });
        }

        const pool = await poolPromise;

        const resultado = await pool.request()

            .input("cod_pro", sql.Char(5), cod_pro.trim())
            .input("cod_emp", sql.Char(5), req.empleado.COD_EMP)
            .input("foto", sql.VarBinary(sql.MAX), imagen)
            .input("latitud", sql.Decimal(10, 7), latitud)
            .input("longitud", sql.Decimal(10, 7), longitud)
            .input("observacion", sql.VarChar(250), observacion || "")

            .query(`
                INSERT INTO dbo.FOTOS_PRODUCTOS (
                    COD_PRO,
                    COD_EMP,
                    FOTO,
                    LATITUD,
                    LONGITUD,
                    OBSERVACION
                )

                OUTPUT INSERTED.COD_FOTO

                SELECT
                    @cod_pro,
                    @cod_emp,
                    @foto,
                    @latitud,
                    @longitud,
                    @observacion

                WHERE EXISTS (
                    SELECT 1 FROM dbo.PRODUCTOS
                    WHERE COD_PRO = @cod_pro
                )

                AND EXISTS (
                    SELECT 1 FROM dbo.EMPLEADOS
                    WHERE COD_EMP = @cod_emp
                    AND ESTADO = 'A'
                );
            `);

        if (resultado.recordset.length === 0) {

            return res.status(400).json({
                success: false,
                mensaje: "Producto o empleado no disponible"
            });
        }

        res.status(201).json({
            success: true,
            mensaje: "Fotografia guardada correctamente",
            cod_foto: resultado.recordset[0].COD_FOTO
        });

    } catch (error) {

        console.error(error);

        res.status(500).json({
            success: false,
            mensaje: "Error al guardar fotografia"
        });
    }
});

// ===================== CONSULTAR FOTOS =====================

app.get("/fotos", verificarSesion, async (req, res) => {

    try {

        const pool = await poolPromise;

        const resultado = await pool.request()

            .input("cod_emp", sql.Char(5), req.empleado.COD_EMP)

            .query(`
                SELECT
                    F.COD_FOTO,
                    F.COD_PRO,
                    P.PRODUCTO,
                    F.COD_EMP,
                    E.USUARIO,
                    F.FOTO,
                    F.LATITUD,
                    F.LONGITUD,
                    F.FECHA,
                    F.OBSERVACION,
                    F.ESTADO

                FROM dbo.FOTOS_PRODUCTOS F

                INNER JOIN dbo.PRODUCTOS P
                    ON F.COD_PRO = P.COD_PRO

                INNER JOIN dbo.EMPLEADOS E
                    ON F.COD_EMP = E.COD_EMP

                WHERE F.ESTADO = 'A'
                    AND F.COD_EMP = @cod_emp

                ORDER BY F.FECHA DESC
            `);

        const fotos = resultado.recordset.map(foto => ({

            ...foto,

            FOTO: "data:image/jpeg;base64," +
                Buffer.from(foto.FOTO).toString("base64")

        }));

        res.json(fotos);

    } catch (error) {

        console.error(error);

        res.status(500).json({
            success: false,
            mensaje: "Error al consultar fotografias"
        });
    }
});

// ===================== MODIFICAR Y REEMPLAZAR =====================

app.put("/fotos/:id", verificarSesion, async (req, res) => {

    try {

        const id = Number(req.params.id);

        const {
            cod_pro,
            observacion,
            foto,
            latitud,
            longitud
        } = req.body;

        if (
            !validarId(id) ||
            !validarProducto(cod_pro) ||
            typeof observacion !== "string" ||
            observacion.length > 250
        ) {

            return res.status(400).json({
                success: false,
                mensaje: "Datos invalidos"
            });
        }

        const reemplazar = foto !== undefined;

        let imagen = null;

        if (reemplazar) {

            imagen = validarImagen(foto);

            if (
                !imagen ||
                !validarCoordenadas(latitud, longitud)
            ) {

                return res.status(400).json({
                    success: false,
                    mensaje: "Imagen o coordenadas invalidas"
                });
            }
        }

        const pool = await poolPromise;

        const consulta = pool.request()

            .input("id", sql.Int, id)
            .input("cod_emp", sql.Char(5), req.empleado.COD_EMP)
            .input("cod_pro", sql.Char(5), cod_pro.trim())
            .input("observacion", sql.VarChar(250), observacion);

        let cambios = `
            COD_PRO = @cod_pro,
            OBSERVACION = @observacion
        `;

        if (reemplazar) {

            consulta
                .input("foto", sql.VarBinary(sql.MAX), imagen)
                .input("latitud", sql.Decimal(10, 7), latitud)
                .input("longitud", sql.Decimal(10, 7), longitud);

            cambios += `,
                FOTO = @foto,
                LATITUD = @latitud,
                LONGITUD = @longitud,
                FECHA = SYSDATETIME()
            `;
        }

        const resultado = await consulta.query(`
            UPDATE dbo.FOTOS_PRODUCTOS

            SET ${cambios}

            WHERE COD_FOTO = @id
                AND COD_EMP = @cod_emp
                AND ESTADO = 'A'

                AND EXISTS (
                    SELECT 1 FROM dbo.PRODUCTOS
                    WHERE COD_PRO = @cod_pro
                )

                AND EXISTS (
                    SELECT 1 FROM dbo.EMPLEADOS
                    WHERE COD_EMP = @cod_emp
                    AND ESTADO = 'A'
                );
        `);

        if (resultado.rowsAffected[0] === 0) {

            return res.status(404).json({
                success: false,
                mensaje: "Fotografia o producto no disponible"
            });
        }

        res.json({
            success: true,
            mensaje: reemplazar
                ? "Fotografia reemplazada correctamente"
                : "Datos modificados correctamente"
        });

    } catch (error) {

        console.error(error);

        res.status(500).json({
            success: false,
            mensaje: "Error al modificar fotografia"
        });
    }
});

// ===================== BAJA LOGICA =====================

app.delete("/fotos/:id", verificarSesion, async (req, res) => {

    try {

        const id = Number(req.params.id);

        if (!validarId(id)) {

            return res.status(400).json({
                success: false,
                mensaje: "Codigo invalido"
            });
        }

        const pool = await poolPromise;

        const resultado = await pool.request()

            .input("id", sql.Int, id)
            .input("cod_emp", sql.Char(5), req.empleado.COD_EMP)

            .query(`
                UPDATE dbo.FOTOS_PRODUCTOS

                SET ESTADO = 'I'

                WHERE COD_FOTO = @id
                    AND COD_EMP = @cod_emp
                    AND ESTADO = 'A'

                    AND EXISTS (
                        SELECT 1 FROM dbo.EMPLEADOS
                        WHERE COD_EMP = @cod_emp
                        AND ESTADO = 'A'
                    );
            `);

        if (resultado.rowsAffected[0] === 0) {

            return res.status(404).json({
                success: false,
                mensaje: "Fotografia no encontrada"
            });
        }

        res.json({
            success: true,
            mensaje: "Fotografia eliminada correctamente"
        });

    } catch (error) {

        console.error(error);

        res.status(500).json({
            success: false,
            mensaje: "Error al eliminar fotografia"
        });
    }
});

// ===================== CONTROL DE ERRORES =====================

app.use((error, req, res, next) => {

    if (error.type === "entity.too.large") {

        return res.status(413).json({
            success: false,
            mensaje: "La fotografia es demasiado grande"
        });
    }

    if (error.type === "entity.parse.failed") {

        return res.status(400).json({
            success: false,
            mensaje: "Formato de datos incorrecto"
        });
    }

    console.error(error);

    res.status(500).json({
        success: false,
        mensaje: "Error interno del servidor"
    });
});

// ===================== INICIAR SERVIDOR =====================

poolPromise.then(() => {

    console.log("Conexion con SQL Server exitosa");

    app.listen(PORT, "0.0.0.0", () => {

        console.log("API Platanitos iniciada");
        console.log("http://localhost:" + PORT);
        console.log("http://192.168.0.13:" + PORT);

    });

}).catch(error => {

    console.error("Error al conectar con SQL Server:", error);

});
