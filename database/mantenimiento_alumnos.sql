CREATE DATABASE IF NOT EXISTS mantenimiento_alumnos;

USE mantenimiento_alumnos;

CREATE TABLE IF NOT EXISTS alumnos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombres VARCHAR(100) NOT NULL,
    apellidos VARCHAR(100) NOT NULL,
    carnet VARCHAR(30) NOT NULL,
    edad INT NOT NULL,
    correo VARCHAR(100)
);


INSERT INTO alumnos (nombres, apellidos, carnet, edad, correo)
VALUES 
('Carlos', 'López', 'A001', 18, 'carlos@gmail.com'),
('María', 'González', 'A002', 19, 'maria@gmail.com'),
('José', 'Ramírez', 'A003', 20, 'jose@gmail.com');