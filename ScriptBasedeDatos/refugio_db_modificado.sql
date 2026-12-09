CREATE DATABASE IF NOT EXISTS refugio_animales CHARACTER SET utf8mb4;
USE refugio_animales;

-- Roles permitidos en USUARIO: 'Administrador' y 'Voluntario'
CREATE TABLE USUARIO (
    id_usuario INT AUTO_INCREMENT PRIMARY KEY,
    nombre     VARCHAR(100),
    correo     VARCHAR(100),
    contrasena VARCHAR(100),
    rol        VARCHAR(50)
);

CREATE TABLE ANIMAL (
    id_animal     INT AUTO_INCREMENT PRIMARY KEY,
    nombre        VARCHAR(100),
    especie       VARCHAR(50),
    raza          VARCHAR(50),
    edad_aprox    INT,
    tamano        VARCHAR(20),
    fecha_rescate DATE,
    lugar_rescate VARCHAR(150),
    estado_actual VARCHAR(50)
);

CREATE TABLE ADOPTANTE (
    id_adoptante      INT AUTO_INCREMENT PRIMARY KEY,
    nombre_completo   VARCHAR(150),
    carnet_id         VARCHAR(20),
    telefono          VARCHAR(20),
    direccion         VARCHAR(150),
    estado_aprobacion VARCHAR(30)
);

CREATE TABLE DONANTE (
    id_donante       INT AUTO_INCREMENT PRIMARY KEY,
    id_usuario       INT,
    nombre_completo  VARCHAR(150),
    carnet_identidad VARCHAR(20),
    telefono         VARCHAR(20),
    direccion        VARCHAR(150),
    FOREIGN KEY (id_usuario) REFERENCES USUARIO(id_usuario)
);

CREATE TABLE DONACIONES (
    id_donacion    INT AUTO_INCREMENT,
    id_donante     INT,
    id_usuario     INT,
    monto          DOUBLE,
    descripcion    VARCHAR(255),
    fecha_donacion DATE,
    PRIMARY KEY (id_donacion, id_donante, id_usuario),
    FOREIGN KEY (id_donante) REFERENCES DONANTE(id_donante),
    FOREIGN KEY (id_usuario) REFERENCES USUARIO(id_usuario)
);

CREATE TABLE HISTORIAL_MEDICO (
    id_historial   INT AUTO_INCREMENT PRIMARY KEY,
    id_animal      INT,
    id_usuario     INT,
    tipo_atencion  VARCHAR(80),
    descripcion    VARCHAR(255),
    fecha_atencion DATE,
    proxima_cita   DATE,
    FOREIGN KEY (id_animal)  REFERENCES ANIMAL(id_animal),
    FOREIGN KEY (id_usuario) REFERENCES USUARIO(id_usuario)
);

-- fecha_solicitud es INT en el diagrama (se guarda como AAAAMMDD)
CREATE TABLE ADOPCION (
    id_adopcion        INT AUTO_INCREMENT PRIMARY KEY,
    id_animal          INT,
    id_adoptante       INT,
    fecha_solicitud    INT,
    estado_solicitud   VARCHAR(30),
    compromiso_firmado BOOLEAN,
    FOREIGN KEY (id_animal)    REFERENCES ANIMAL(id_animal),
    FOREIGN KEY (id_adoptante) REFERENCES ADOPTANTE(id_adoptante)
);

CREATE TABLE SEGUIMIENTO_POST_ADOPCION (
    id_seguimiento        INT AUTO_INCREMENT,
    id_adopcion           INT,
    fecha_seguimiento     DATE,
    observaciones         VARCHAR(255),
    fotografias_evidencia VARCHAR(255),
    PRIMARY KEY (id_seguimiento, id_adopcion),
    FOREIGN KEY (id_adopcion) REFERENCES ADOPCION(id_adopcion)
);

--  DATOS (15 por tabla)

INSERT INTO USUARIO (id_usuario, nombre, correo, contrasena, rol) VALUES
(1,  'Ana Rojas',        'ana.rojas@refugio.org',      'hash_001', 'Administrador'),
(2,  'Luis Vargas',      'luis.vargas@refugio.org',    'hash_002', 'Voluntario'),
(3,  'María Flores',     'maria.flores@refugio.org',   'hash_003', 'Voluntario'),
(4,  'Jorge Condori',    'jorge.condori@refugio.org',  'hash_004', 'Administrador'),
(5,  'Lucía Mendoza',    'lucia.mendoza@refugio.org',  'hash_005', 'Voluntario'),
(6,  'Pablo Salazar',    'pablo.salazar@refugio.org',  'hash_006', 'Voluntario'),
(7,  'Carla Rivera',     'carla.rivera@refugio.org',   'hash_007', 'Voluntario'),
(8,  'Diego Choque',     'diego.choque@refugio.org',   'hash_008', 'Administrador'),
(9,  'Valeria Arce',     'valeria.arce@refugio.org',   'hash_009', 'Voluntario'),
(10, 'Mateo Guzmán',     'mateo.guzman@refugio.org',   'hash_010', 'Administrador'),
(11, 'Daniela Pinto',    'daniela.pinto@refugio.org',  'hash_011', 'Voluntario'),
(12, 'Sergio Camacho',   'sergio.camacho@refugio.org', 'hash_012', 'Voluntario'),
(13, 'Paola Terrazas',   'paola.terrazas@refugio.org', 'hash_013', 'Voluntario'),
(14, 'Andrés Lazarte',   'andres.lazarte@refugio.org', 'hash_014', 'Administrador'),
(15, 'Fernanda Ibáñez',  'fernanda.ibanez@refugio.org','hash_015', 'Voluntario');

INSERT INTO ANIMAL (id_animal, nombre, especie, raza, edad_aprox, tamano, fecha_rescate, lugar_rescate, estado_actual) VALUES
(1,  'Rocky',  'Perro', 'Mestizo',          3,  'Mediano', '2026-01-10', 'Av. Blanco Galindo',        'Adoptado'),
(2,  'Luna',   'Gato',  'Siamés',           2,  'Pequeño', '2026-01-22', 'Plaza 14 de Septiembre',    'En tratamiento'),
(3,  'Max',    'Perro', 'Labrador',         5,  'Grande',  '2026-02-03', 'Parque Lincoln',            'En refugio'),
(4,  'Nala',   'Perro', 'Pastor Alemán',    4,  'Grande',  '2026-02-15', 'Av. Petrolera',             'En refugio'),
(5,  'Tom',    'Gato',  'Mestizo',          1,  'Pequeño', '2026-02-28', 'Mercado La Cancha',         'Adoptado'),
(6,  'Bella',  'Perro', 'Beagle',           6,  'Mediano', '2026-03-07', 'Av. Ayacucho',              'En refugio'),
(7,  'Simba',  'Gato',  'Naranja común',    2,  'Pequeño', '2026-03-19', 'Colcapirhua',               'En proceso de adopción'),
(8,  'Toby',   'Perro', 'Chihuahua',        7,  'Pequeño', '2026-04-02', 'Quillacollo',               'En refugio'),
(9,  'Kira',   'Perro', 'Husky',            3,  'Grande',  '2026-04-14', 'Sacaba',                    'Adoptado'),
(10, 'Mía',    'Gato',  'Persa',            4,  'Pequeño', '2026-05-01', 'Av. América',               'En tratamiento'),
(11, 'Duke',   'Perro', 'Rottweiler',       5,  'Grande',  '2026-05-20', 'Av. Circunvalación',        'En refugio'),
(12, 'Coco',   'Perro', 'Poodle',           8,  'Pequeño', '2026-06-08', 'Cala Cala',                 'En refugio'),
(13, 'Pelusa', 'Gato',  'Angora',           1,  'Pequeño', '2026-07-12', 'Av. Heroínas',              'Adoptado'),
(14, 'Zeus',   'Perro', 'Mestizo',          2,  'Mediano', '2026-08-25', 'Parque Cristo de la Concordia','En refugio'),
(15, 'Lola',   'Perro', 'Cocker Spaniel',   6,  'Mediano', '2026-09-30', 'Tiquipaya',                 'En proceso de adopción');

INSERT INTO ADOPTANTE (id_adoptante, nombre_completo, carnet_id, telefono, direccion, estado_aprobacion) VALUES
(1,  'Carlos Mamani',      '7894561 CB', '70712345', 'Calle Bolívar 123',        'Aprobado'),
(2,  'Sofía Quispe',       '6543210 CB', '71198765', 'Av. América 456',          'Pendiente'),
(3,  'Ricardo Alvarado',   '5432109 CB', '72234567', 'Calle Jordán 789',         'Aprobado'),
(4,  'Patricia Montaño',   '8123456 CB', '73345678', 'Av. Ayacucho 234',         'Aprobado'),
(5,  'Fabián Zurita',      '4321098 CB', '74456789', 'Calle Sucre 567',          'Rechazado'),
(6,  'Gabriela Vega',      '9012345 CB', '75567890', 'Av. Libertador 890',       'Aprobado'),
(7,  'Hugo Balderrama',    '3210987 CB', '76678901', 'Calle Nataniel Aguirre 12','Pendiente'),
(8,  'Marcela Ortuño',     '6789012 CB', '77789012', 'Av. Oquendo 345',          'Aprobado'),
(9,  'Iván Cabrera',       '2109876 CB', '78890123', 'Calle España 678',         'Aprobado'),
(10, 'Natalia Soliz',      '7654321 CB', '79901234', 'Av. Villazón 901',         'Pendiente'),
(11, 'Oscar Lima',         '1098765 CB', '60012345', 'Calle Colombia 234',       'Aprobado'),
(12, 'Rosa Cussi',         '5678901 CB', '61123456', 'Av. Pando 567',            'Rechazado'),
(13, 'Tomás Ledezma',      '8901234 CB', '62234567', 'Calle Lanza 890',          'Aprobado'),
(14, 'Elena Prado',        '3456789 CB', '63345678', 'Av. Salamanca 123',        'Aprobado'),
(15, 'Walter Peredo',      '4567890 CB', '64456789', 'Calle Tarata 456',         'Pendiente');

INSERT INTO DONANTE (id_donante, id_usuario, nombre_completo, carnet_identidad, telefono, direccion) VALUES
(1,  1,  'Veterinaria Andina S.R.L.', '1020304 CB', '4412345',  'Av. Ayacucho 789'),
(2,  1,  'Pedro Gutiérrez',           '5566778 CB', '72233445', 'Calle Jordán 321'),
(3,  2,  'Mónica Escalera',           '6677889 CB', '73344556', 'Av. Blanco Galindo 100'),
(4,  3,  'Alfredo Rocha',             '7788990 CB', '74455667', 'Calle Antezana 202'),
(5,  4,  'Inés Villarroel',           '8899001 CB', '75566778', 'Av. Santa Cruz 303'),
(6,  5,  'Raúl Zambrana',             '9900112 CB', '76677889', 'Calle Calama 404'),
(7,  6,  'Verónica Durán',            '1011223 CB', '77788990', 'Av. Uyuni 505'),
(8,  7,  'Mario Taboada',             '1122334 CB', '78899001', 'Calle Ladislao Cabrera 606'),
(9,  8,  'Silvia Revollo',            '1233445 CB', '79900112', 'Av. Beijing 707'),
(10, 9,  'Héctor Pozo',               '1344556 CB', '60011223', 'Calle Punata 808'),
(11, 10, 'Clínica Mascotas Felices',  '1455667 CB', '4423456',  'Av. Melchor Pérez 909'),
(12, 11, 'Lidia Barrientos',          '1566778 CB', '61122334', 'Calle Reza 111'),
(13, 12, 'Gonzalo Arnez',             '1677889 CB', '62233445', 'Av. Aniceto Arce 222'),
(14, 13, 'Karen Delgadillo',          '1788990 CB', '63344556', 'Calle Baptista 333'),
(15, 14, 'Alimentos Pet Bolivia',     '1899001 CB', '4434567',  'Av. Capitán Ustariz 444');

INSERT INTO DONACIONES (id_donacion, id_donante, id_usuario, monto, descripcion, fecha_donacion) VALUES
(1,  1,  1,  1500.00, 'Donación para vacunas',            '2026-01-15'),
(2,  2,  1,   200.50, 'Donación de alimento',             '2026-02-01'),
(3,  3,  2,   350.00, 'Medicamentos para tratamiento',    '2026-02-18'),
(4,  4,  3,   120.00, 'Compra de collares y correas',     '2026-03-05'),
(5,  5,  4,   800.00, 'Mantenimiento de jaulas',          '2026-03-22'),
(6,  6,  5,   450.75, 'Alimento balanceado',              '2026-04-10'),
(7,  7,  6,   100.00, 'Donación general',                 '2026-04-28'),
(8,  8,  7,   600.00, 'Esterilizaciones',                 '2026-05-16'),
(9,  9,  8,  2000.00, 'Construcción de caniles',          '2026-06-03'),
(10, 10, 9,   275.25, 'Vacunas antirrábicas',             '2026-06-21'),
(11, 11, 10, 1200.00, 'Cirugía de emergencia',            '2026-07-09'),
(12, 12, 11,   90.00, 'Mantas y camas',                   '2026-08-14'),
(13, 13, 12,  500.00, 'Alimento para gatos',              '2026-09-02'),
(14, 14, 13,  300.00, 'Desparasitantes',                  '2026-10-11'),
(15, 15, 14, 1800.00, 'Alimento para 3 meses',            '2026-11-05');

INSERT INTO HISTORIAL_MEDICO (id_historial, id_animal, id_usuario, tipo_atencion, descripcion, fecha_atencion, proxima_cita) VALUES
(1,  1,  2,  'Vacuna',          'Vacuna antirrábica',                 '2026-01-12', '2027-01-12'),
(2,  2,  2,  'Tratamiento',     'Infección ocular',                   '2026-01-24', '2026-02-07'),
(3,  3,  5,  'Desparasitación', 'Desparasitación interna',            '2026-02-05', NULL),
(4,  4,  5,  'Vacuna',          'Vacuna múltiple',                    '2026-02-17', '2027-02-17'),
(5,  5,  9,  'Esterilización',  'Cirugía sin complicaciones',         '2026-03-02', '2026-03-16'),
(6,  6,  9,  'Control',         'Control general de salud',           '2026-03-09', '2026-09-09'),
(7,  7,  13, 'Vacuna',          'Triple felina',                      '2026-03-21', '2027-03-21'),
(8,  8,  13, 'Tratamiento',     'Problemas dentales',                 '2026-04-04', '2026-04-18'),
(9,  9,  2,  'Vacuna',          'Vacuna antirrábica',                 '2026-04-16', '2027-04-16'),
(10, 10, 5,  'Tratamiento',     'Alergia en la piel',                 '2026-05-03', '2026-05-17'),
(11, 11, 9,  'Control',         'Revisión por cojera',                '2026-05-22', '2026-06-22'),
(12, 12, 13, 'Desparasitación', 'Desparasitación externa',            '2026-06-10', NULL),
(13, 13, 2,  'Vacuna',          'Triple felina',                      '2026-07-14', '2027-07-14'),
(14, 14, 5,  'Esterilización',  'Castración',                         '2026-08-27', '2026-09-10'),
(15, 15, 9,  'Control',         'Control post-operatorio',            '2026-10-02', '2026-11-02');

INSERT INTO ADOPCION (id_adopcion, id_animal, id_adoptante, fecha_solicitud, estado_solicitud, compromiso_firmado) VALUES
(1,  1,  1,  20260120, 'Aprobada',  TRUE),
(2,  2,  2,  20260205, 'Pendiente', FALSE),
(3,  3,  3,  20260220, 'Aprobada',  TRUE),
(4,  4,  4,  20260310, 'Aprobada',  TRUE),
(5,  5,  5,  20260325, 'Rechazada', FALSE),
(6,  6,  6,  20260411, 'Aprobada',  TRUE),
(7,  7,  7,  20260429, 'Pendiente', FALSE),
(8,  8,  8,  20260518, 'Aprobada',  TRUE),
(9,  9,  9,  20260606, 'Aprobada',  TRUE),
(10, 10, 10, 20260624, 'Pendiente', FALSE),
(11, 11, 11, 20260712, 'Aprobada',  TRUE),
(12, 12, 12, 20260816, 'Rechazada', FALSE),
(13, 13, 13, 20260905, 'Aprobada',  TRUE),
(14, 14, 14, 20261014, 'Aprobada',  TRUE),
(15, 15, 15, 20261108, 'Pendiente', FALSE);

INSERT INTO SEGUIMIENTO_POST_ADOPCION (id_seguimiento, id_adopcion, fecha_seguimiento, observaciones, fotografias_evidencia) VALUES
(1,  1,  '2026-02-20', 'El perro está sano y bien adaptado.',      'seg/ad01_a.jpg;seg/ad01_b.jpg'),
(2,  2,  '2026-03-05', 'Visita pendiente de confirmar.',           'seg/ad02_a.jpg'),
(3,  3,  '2026-03-20', 'Buen estado, come con normalidad.',        'seg/ad03_a.jpg'),
(4,  4,  '2026-04-10', 'Se adaptó rápido a la familia.',           'seg/ad04_a.jpg;seg/ad04_b.jpg'),
(5,  5,  '2026-04-25', 'Adopción no concretada.',                  'seg/ad05_a.jpg'),
(6,  6,  '2026-05-11', 'Vive en casa con patio, muy activo.',      'seg/ad06_a.jpg'),
(7,  7,  '2026-05-29', 'Seguimiento por llamada telefónica.',      'seg/ad07_a.jpg'),
(8,  8,  '2026-06-18', 'Peso adecuado, vacunas al día.',           'seg/ad08_a.jpg;seg/ad08_b.jpg'),
(9,  9,  '2026-07-06', 'Excelente cuidado por parte del adoptante.','seg/ad09_a.jpg'),
(10, 10, '2026-07-24', 'Se recomienda nueva visita.',              'seg/ad10_a.jpg'),
(11, 11, '2026-08-12', 'El animal está tranquilo y saludable.',    'seg/ad11_a.jpg'),
(12, 12, '2026-09-16', 'Sin seguimiento por rechazo.',             'seg/ad12_a.jpg'),
(13, 13, '2026-10-05', 'Gata juguetona y bien alimentada.',        'seg/ad13_a.jpg;seg/ad13_b.jpg'),
(14, 14, '2026-11-14', 'Buena convivencia con otras mascotas.',    'seg/ad14_a.jpg'),
(15, 15, '2026-12-08', 'Seguimiento programado.',                  'seg/ad15_a.jpg');
