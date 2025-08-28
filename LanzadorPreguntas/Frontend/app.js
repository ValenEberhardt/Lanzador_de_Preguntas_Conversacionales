// app.js

const botonGenerar = document.getElementById('botonGenerar');
const temaInput = document.getElementById('temaInput');
const preguntaDisplay = document.getElementById('preguntaDisplay');

// Agrega un "listener" para el clic en el botón
botonGenerar.addEventListener('click', async () => {
    const tema = temaInput.value;
    if (!tema) {
        preguntaDisplay.textContent = 'Por favor, ingresa un tema.';
        return;
    }
    preguntaDisplay.textContent = 'Generando pregunta...';

    try {
        // La URL de tu endpoint de la API
        const apiUrl = `https://localhost:5273/api/preguntas/generar?tema=${encodeURIComponent(tema)}`;
        
        // Usa fetch para enviar la petición a tu API
        const response = await fetch(apiUrl);

        if (!response.ok) {
            throw new Error('Error en la API: ' + response.statusText);
        }

        // Lee el texto de la respuesta y actualiza el HTML
        const pregunta = await response.text();
        responseContainer.innerHTML = `<strong>Respuesta:</strong> ${pregunta}`;


    } catch (error) {
        console.error('Error:', error);
        preguntaDisplay.textContent = 'Ocurrió un error. Inténtalo de nuevo.';
    }
});