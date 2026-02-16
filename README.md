🔗 Cross.Set.Web.Api.MQConnectionManager



Cross.Set.Web.Api.MQConnectionManager es una API diseñada para centralizar y administrar la gestión de conexiones hacia sistemas de mensajería empresarial (Message Queue), proporcionando una capa estandarizada y desacoplada para la comunicación asincrónica entre aplicaciones.



📌 Descripción



Este proyecto abstrae la lógica de conexión, envío y recepción de mensajes MQ, permitiendo a las aplicaciones consumidoras interactuar con colas de mensajería sin preocuparse por detalles de bajo nivel como:



Inicialización de conexiones



Manejo de credenciales



Reconexiones automáticas



Control de errores



Gestión de sesiones



Logging y monitoreo



Funciona como un componente middleware reutilizable, ideal para entornos empresariales con alta demanda transaccional.



🚀 Características



✅ Administración centralizada de conexiones MQ



🔄 Reconexión automática ante fallos



📤 Publicación de mensajes en colas configuradas



📥 Consumo controlado de mensajes



🛡️ Manejo seguro de configuración y credenciales



📊 Registro de eventos y manejo estructurado de excepciones



⚙️ Configuración externa desacoplada



🏗️ Arquitectura



La solución está diseñada bajo principios de:



Separación de responsabilidades



Bajo acoplamiento



Configuración por entorno



Manejo robusto de excepciones



Escalabilidad y reutilización



Actúa como una capa intermedia entre los sistemas consumidores y el proveedor de mensajería.



🎯 Casos de Uso



Integración con core bancario



Comunicación asincrónica entre microservicios



Procesamiento de eventos empresariales



Orquestación de flujos transaccionales



Sistemas batch o notificaciones



🧩 Objetivo



Reducir la complejidad de integración con sistemas MQ proporcionando una API consistente, robusta y mantenible para entornos empresariales.

