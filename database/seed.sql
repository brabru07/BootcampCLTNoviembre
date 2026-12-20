-- Datos de ejemplo opcionales para probar la API en otro equipo.
-- Uso (PostgreSQL local):
--   psql -U postgres -d bootcamp_clt -f database/schema.sql
--   psql -U postgres -d bootcamp_clt -f database/seed.sql
--
-- Es idempotente: solo inserta los productos cuyo nombre aún no existe,
-- por lo que se puede ejecutar varias veces sin duplicar registros.

INSERT INTO products (name, description, price, stock)
SELECT v.name, v.description, v.price, v.stock
FROM (
    VALUES
        -- Periféricos
        ('Teclado Mecanico RGB', 'Teclado mecanico con switches tactiles y retroiluminacion', 89.99, 15),
        ('Mouse Inalambrico Pro', 'Sensor optico de alta precision y bateria recargable', 45.50, 30),
        ('Auriculares Studio', 'Cancelacion pasiva de ruido con microfono integrado', 64.90, 22),
        ('Webcam Full HD 1080p', 'Camara con autofoco y doble microfono para videollamadas', 54.99, 18),
        ('Microfono Condensador USB', 'Microfono de estudio plug and play con brazo articulado', 79.00, 12),
        ('Teclado Inalambrico Slim', 'Perfil bajo, conexion Bluetooth para hasta 3 dispositivos', 39.90, 25),
        ('Mouse Gamer 16000 DPI', 'Sensor optico de alta gama con 8 botones programables', 59.99, 20),
        ('Alfombrilla XL Gaming', 'Superficie extendida antideslizante 900x400 mm', 19.90, 40),
        ('Parlantes Bluetooth 2.0', 'Parlantes compactos con subwoofer y conexion AUX', 49.90, 16),
        ('Hub USB-C 7 en 1', 'Adaptador con HDMI 4K, USB 3.0, lector SD y carga PD', 34.99, 28),

        -- Monitores y video
        ('Monitor 27" IPS QHD', 'Pantalla 2560x1440 a 144Hz para desarrollo y diseno', 329.00, 8),
        ('Monitor 24" Full HD', 'Panel IPS 1920x1080 con bordes ultradelgados', 149.99, 14),
        ('Monitor UltraWide 34"', 'Relacion 21:9 curvo para multitarea y edicion', 549.00, 5),
        ('Proyector Portatil 1080p', 'Proyector LED con HDMI y WiFi integrado', 279.00, 7),

        -- Almacenamiento
        ('SSD NVMe 1TB Gen4', 'Unidad M.2 con lecturas de hasta 7000 MB/s', 109.99, 20),
        ('SSD SATA 500GB', 'Disco de estado solido 2.5" para actualizar equipos', 49.90, 26),
        ('Disco Duro Externo 4TB', 'Almacenamiento USB 3.0 con respaldo automatico', 99.50, 11),
        ('Pendrive 128GB USB 3.2', 'Memoria flash compacta de alta velocidad', 18.99, 50),
        ('Tarjeta MicroSD 256GB', 'Clase A2 U3 ideal para camaras y drones', 29.90, 35),
        ('NAS 2 Bahias', 'Almacenamiento en red con RAID 0/1 y acceso remoto', 219.00, 6),

        -- Componentes de PC
        ('Procesador 8 Nucleos', 'CPU de ultima generacion para estaciones de trabajo', 379.00, 9),
        ('Tarjeta Grafica 12GB', 'GPU dedicada para gaming y aceleracion de IA', 629.00, 4),
        ('Memoria RAM DDR5 32GB', 'Kit dual channel 2x16GB a 5600 MHz', 129.99, 17),
        ('Placa Madre ATX', 'Chipset de gama alta con PCIe 5.0 y WiFi 6E', 249.00, 10),
        ('Fuente 750W 80 Plus Gold', 'Fuente modular con protecciones y ventilador silencioso', 119.00, 13),
        ('Gabinete ATX con Vidrio', 'Chasis con flujo de aire optimizado y panel lateral templado', 89.90, 15),
        ('Refrigeracion Liquida 240mm', 'Kit AIO con bomba silenciosa y radiador doble', 109.00, 12),
        ('Ventilador RGB 120mm', 'Ventilador PWM con iluminacion direccionable (pack x3)', 44.90, 24),

        -- Redes y conectividad
        ('Router WiFi 6 Mesh', 'Cobertura para todo el hogar con roaming sin cortes', 159.00, 12),
        ('Switch Gigabit 8 Puertos', 'Switch no gestionado plug and play para oficina', 39.99, 18),
        ('Access Point PoE', 'Punto de acceso de techo con alimentacion por Ethernet', 89.00, 10),

        -- Energía y accesorios
        ('Estabilizador 1000VA', 'Proteccion de voltaje con regulacion automatica', 54.90, 16),
        ('UPS 1500VA', 'Respaldo de energia con autonomia para equipos criticos', 189.00, 7),
        ('Soporte para Laptop Ajustable', 'Base de aluminio ergonomica con altura regulable', 29.90, 30),
        ('Mochila Antirrobo para Notebook', 'Compartimento acolchado 15.6" con puerto USB', 44.50, 21),
        ('Cargador GaN 100W', 'Cargador ultrarrapido multipuerto USB-C', 49.99, 22),

        -- Smart home / oficina
        ('Camara de Seguridad WiFi', 'Camara IP 2K con vision nocturna y deteccion de movimiento', 69.90, 14),
        ('Enchufe Inteligente', 'Toma controlable por app y asistentes de voz', 14.99, 60),
        ('Lampara de Escritorio LED', 'Luz regulable con puerto de carga USB y temperatura de color', 34.90, 23),
        ('Silla Ergonomica Oficina', 'Respaldo lumbar ajustable y apoyabrazos 4D', 259.00, 6)
) AS v(name, description, price, stock)
WHERE NOT EXISTS (
    SELECT 1 FROM products p WHERE p.name = v.name
);
