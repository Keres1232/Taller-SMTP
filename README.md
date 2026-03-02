# Taller-SMTP
Desarrollar de manera individual un pequeño juego en Unity que integre un sistema de notificaciones por email utilizando el código SMTP proporcionado.
# Unity SMTP Email Notification System

## Descripción del Proyecto

Este proyecto consiste en el desarrollo de un mini videojuego en Unity que integra un sistema de notificaciones por correo electrónico utilizando el protocolo SMTP.

El objetivo principal es demostrar la correcta integración entre:

- Lógica del videojuego
- Interfaz de usuario en Unity
- Generación dinámica de mensajes
- Envío real de correos electrónicos mediante SMTP

El sistema permite enviar un correo electrónico automáticamente cuando ocurre un evento dentro del juego.

---

## Objetivo Académico

Evidenciar la comunicación entre una aplicación interactiva desarrollada en Unity y un servicio externo de correo electrónico, mostrando el flujo completo desde el evento del juego hasta la recepción del email.

---

## Funcionamiento del Mini Juego

El proyecto implementa una interfaz simple donde el usuario puede:

1. Ingresar un correo electrónico destino.
2. Activar un evento mediante un botón.
3. Generar una notificación automática.
4. Enviar un correo real usando SMTP.
5. Visualizar el estado del envío en pantalla.

---

## Evento que Dispara la Notificación

La notificación por correo se activa cuando el usuario presiona el botón:

ENVIAR EMAIL TEST

### Flujo del Evento

Usuario → Interfaz Unity → Evento UI → Sistema SMTP → Envío Email

Pasos:

1. El usuario escribe el correo destino.
2. Presiona el botón de prueba.
3. El sistema valida la información ingresada.
4. Se construye dinámicamente el mensaje.
5. Se realiza la conexión SMTP.
6. El correo es enviado.
7. El resultado se muestra en la interfaz.

Este evento simula situaciones reales como:

- Fin de partida
- Notificación de puntaje
- Reporte automático del sistema

---

## Flujo Básico de Envío SMTP

Jugador  
↓  
UI (Canvas Unity)  
↓  
UIManager.cs  
↓  
EmailSender.cs  
↓  
Servidor SMTP Gmail  
↓  
Correo recibido  

### Proceso Técnico

1. Creación del objeto MailMessage.
2. Definición de:
   - Remitente
   - Destinatario
   - Asunto
   - Cuerpo del mensaje
3. Configuración del cliente SMTP:
   - Servidor: smtp.gmail.com
   - Puerto: 587
   - SSL habilitado
4. Autenticación mediante credenciales.
5. Envío del mensaje al servidor.
6. Recepción del resultado del servidor SMTP.

---

## Generación Dinámica del Mensaje

El contenido del correo se genera dinámicamente desde Unity.

Incluye:

- Fecha y hora del sistema
- Información generada durante la ejecución
- Texto personalizado del evento

Ejemplo:

Correo enviado desde Unity  
Evento activado correctamente  
Fecha y hora generadas automáticamente

---

## Manejo de Respuestas del Servidor

El sistema implementa manejo de excepciones mediante bloques try/catch.

### Envío Exitoso

Cuando el servidor SMTP acepta el mensaje:

- Se registra en la consola de Unity.
- La interfaz muestra:

Email enviado correctamente

---

### Error de Envío

El sistema captura errores como:

- Fallos de autenticación
- Problemas de red
- Correo inválido
- Bloqueos del servidor

Ejemplo:

Error: Authentication Required

El error es:

- Capturado mediante excepción
- Mostrado en consola
- Visualizado en la interfaz del usuario

---

## Interfaz de Usuario

La interfaz fue diseñada para mostrar claramente el flujo completo del sistema.

Incluye:

- Campo de ingreso de correo electrónico
- Botón de activación del evento
- Texto de estado del envío

Esto permite visualizar en tiempo real el resultado del proceso SMTP.

---

## Arquitectura del Proyecto

Assets/
│
├── Scripts/
│   ├── EmailSender.cs
│   └── UIManager.cs
│
├── Scenes/
│   └── MainScene.unity

---

## Tecnologías Utilizadas

- Unity Engine
- C#
- TextMeshPro
- System.Net.Mail
- SMTP Gmail
- GitHub

---

## Configuración SMTP

El proyecto utiliza el servidor SMTP de Gmail:

- Servidor: smtp.gmail.com
- Puerto: 587
- Seguridad: SSL/TLS
- Autenticación mediante App Password

---

## Cómo Ejecutar el Proyecto

1. Clonar el repositorio:

git clone https://github.com/USUARIO/NOMBRE-REPO.git

2. Abrir el proyecto con Unity Hub.
3. Cargar la escena principal.
4. Presionar Play.
5. Ingresar un correo electrónico válido.
6. Presionar el botón de envío.

---

## Video Demostración

Agregar aquí el enlace del video solicitado:

https://link-del-video

---

## Aprendizajes Obtenidos

- Integración de servicios externos en Unity.
- Uso del protocolo SMTP desde C#.
- Manejo de eventos UI.
- Generación dinámica de contenido.
- Manejo de errores del servidor.

---

## Conclusión

El proyecto demuestra exitosamente la integración entre un entorno interactivo desarrollado en Unity y un sistema real de comunicación por correo electrónico, evidenciando el flujo completo desde un evento del juego hasta la notificación automática al usuario.

---

## Autor

Nombre del estudiante  
Ingeniería Multimedia  
Universidad de San Buenaventura