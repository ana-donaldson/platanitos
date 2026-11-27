/* ==========================================================================
   script.js – ABM de usuarios (en memoria)
   ========================================================================== */

let users = [];
let editingId = null;

document.addEventListener('deviceready', () => {
    const form = document.getElementById('userForm');
    if (form) {
        form.addEventListener('submit', (e) => {
            e.preventDefault();
            const name = document.getElementById('nameInput').value.trim();
            const email = document.getElementById('emailInput').value.trim();
            if (!name || !email) return;

            if (editingId !== null) {
                updateUser(editingId, name, email);
            } else {
                addUser(name, email);
            }
            document.getElementById('nameInput').value = '';
            document.getElementById('emailInput').value = '';
        });
    }

    // Datos de ejemplo
    addUser('Pedro Sanchez', 'pedro@eestn1.edu.ar');
    addUser('William Perez', 'willy@eestn1.edu.ar');
}, false);

function renderTable() {
    const tableBody = document.getElementById('userTableBody');
    if (!tableBody) return;
    tableBody.innerHTML = '';
    users.forEach(user => {
        const row = document.createElement('tr');
        row.innerHTML = `
            <td>${user.name}</td>
            <td>${user.email}</td>
            <td class="actions">
                <button class="edit-btn" onclick="editUser(${user.id})">Editar</button>
                <button class="delete-btn" onclick="deleteUser(${user.id})">Eliminar</button>
            </td>
        `;
        tableBody.appendChild(row);
    });
}

function addUser(name, email) {
    const newUser = { id: Date.now(), name, email };
    users.push(newUser);
    renderTable();
}

function editUser(id) {
    const user = users.find(u => u.id === id);
    if (!user) return;
    document.getElementById('nameInput').value = user.name;
    document.getElementById('emailInput').value = user.email;
    editingId = id;
    const btn = document.getElementById('addButton');
    if (btn) btn.textContent = 'Actualizar';
}

function updateUser(id, name, email) {
    const user = users.find(u => u.id === id);
    if (!user) return;
    user.name = name;
    user.email = email;
    editingId = null;
    const btn = document.getElementById('addButton');
    if (btn) btn.textContent = 'Agregar';
    renderTable();
}

function deleteUser(id) {
    if (confirm('¿Eliminar este usuario?')) {
        users = users.filter(u => u.id !== id);
        renderTable();
    }
}