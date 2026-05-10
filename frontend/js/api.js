const API_URL = "http://localhost:5078/api/tasks";

async function readError(response) {
    try {
        const data = await response.json();
        return data.message || "Ошибка запроса";
    } catch {
        return "Ошибка запроса";
    }
}

async function getAllTasks() {
    const response = await fetch(API_URL);

    if (!response.ok) {
        throw new Error(await readError(response));
    }

    return await response.json();
}

async function createTask(title, description) {
    const response = await fetch(API_URL, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            title,
            description,
            isCompleted: false
        })
    });

    if (!response.ok) {
        throw new Error(await readError(response));
    }

    return await response.json();
}

async function updateTask(id, title, description, isCompleted) {
    const response = await fetch(`${API_URL}/${id}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            id,
            title,
            description,
            isCompleted
        })
    });

    if (!response.ok) {
        throw new Error(await readError(response));
    }

    return await response.json();
}

async function deleteTask(id) {
    const response = await fetch(`${API_URL}/${id}`, {
        method: "DELETE"
    });

    if (!response.ok) {
        throw new Error(await readError(response));
    }
}
