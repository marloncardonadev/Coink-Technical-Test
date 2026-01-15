--Crear Base de datos
CREATE DATABASE user_management_db;

--Crear tablas
CREATE TABLE country (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE department (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    country_id INT NOT NULL,
    CONSTRAINT fk_department_country
        FOREIGN KEY (country_id)
        REFERENCES country(id)
        ON DELETE RESTRICT
);

CREATE TABLE municipality (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    department_id INT NOT NULL,
    CONSTRAINT fk_municipality_department
        FOREIGN KEY (department_id)
        REFERENCES department(id)
        ON DELETE RESTRICT
);

CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    phone VARCHAR(20) NOT NULL,
    address VARCHAR(255) NOT NULL,
    country_id INT NOT NULL,
    department_id INT NOT NULL,
    municipality_id INT NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_user_country
        FOREIGN KEY (country_id)
        REFERENCES country(id),

    CONSTRAINT fk_user_department
        FOREIGN KEY (department_id)
        REFERENCES department(id),

    CONSTRAINT fk_user_municipality
        FOREIGN KEY (municipality_id)
        REFERENCES municipality(id)
);


--Insertar seed de datos
INSERT INTO country (name) VALUES
('Colombia'),
('Argentina');

INSERT INTO department (name, country_id) VALUES
('Antioquia', 1),
('Cundinamarca', 1),
('Buenos Aires', 2);

INSERT INTO municipality (name, department_id) VALUES
('Medellín', 1),
('Envigado', 1),
('Bogotá', 2),
('La Plata', 3);

--Crear procedimiento almacenado
CREATE OR REPLACE PROCEDURE sp_create_user(
    p_name VARCHAR,
    p_phone VARCHAR,
    p_address VARCHAR,
    p_country_id INT,
    p_department_id INT,
    p_municipality_id INT
)
LANGUAGE plpgsql
AS $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM country WHERE id = p_country_id
    ) THEN
        RAISE EXCEPTION 'Country does not exist';
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM department
        WHERE id = p_department_id
          AND country_id = p_country_id
    ) THEN
        RAISE EXCEPTION 'Department does not belong to the specified country';
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM municipality
        WHERE id = p_municipality_id
          AND department_id = p_department_id
    ) THEN
        RAISE EXCEPTION 'Municipality does not belong to the specified department';
    END IF;

    -- Insert User
    INSERT INTO users (
        name,
        phone,
        address,
        country_id,
        department_id,
        municipality_id
    )
    VALUES (
        p_name,
        p_phone,
        p_address,
        p_country_id,
        p_department_id,
        p_municipality_id
    );
END;
$$;


