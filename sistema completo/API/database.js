
const sql = require("mssql/msnodesqlv8");

const config = {
    server: "localhost\\SQLEXPRESS",
    database: "PLATANITOS",
    options: {
        trustedConnection: true,
        trustServerCertificate: true
    }
};

const pool = new sql.ConnectionPool(config);

const poolPromise = pool.connect();

module.exports = {
    sql,
    poolPromise
};
