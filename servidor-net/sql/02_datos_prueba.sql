-- Datos de prueba de Innovation Hub.
-- Ejecutar una sola vez sobre la base recién creada.

USE InnovationHub;
GO

-- Competencias disponibles.
INSERT INTO Competencias (Nombre)
VALUES
    (N'JavaScript'),
    (N'React'),
    (N'HTML'),
    (N'CSS'),
    (N'C#'),
    (N'Java'),
    (N'Python'),
    (N'SQL'),
    (N'Diseño UX/UI'),
    (N'Git'),
    (N'Análisis de datos'),
    (N'Gestión de proyectos'),
    (N'Investigación'),
    (N'Comunicación'),
    (N'Trabajo en equipo'),
    (N'MongoDB'),
    (N'Node.js'),
    (N'Bootstrap'),
    (N'ASP.NET Core'),
    (N'Entity Framework Core'),
    (N'SQL Server'),
    (N'Figma'),
    (N'Programación'),
    (N'Diseño gráfico');
GO

-- Etiquetas de las iniciativas.
INSERT INTO Etiquetas (Nombre)
VALUES
    (N'Tecnología'),
    (N'Educación'),
    (N'Innovación'),
    (N'Sostenibilidad'),
    (N'Salud'),
    (N'Comunidad'),
    (N'Investigación'),
    (N'Emprendimiento');
GO

-- Usuarios de prueba. Contraseña: Prueba123
INSERT INTO Usuarios
    (Nombre, Correo, ContrasenaHash, Carrera, Disponibilidad)
VALUES
    (
        N'Ana Rodríguez',
        N'ana@ejemplo.com',
        N'AQAAAAIAAYagAAAAEIE3L+9aWJuBVO7WFb1I6aKxJLVQ2XzA6RtwnrUoOeYnqOZTYVRzTfJWmK+6GHZcAg==',
        N'Ingeniería en Software',
        N'Tardes'
    ),
    (
        N'Carlos Mora',
        N'carlos@ejemplo.com',
        N'AQAAAAIAAYagAAAAEGZbi3WOIDUexl9EVbBnZdRFPX6bKdCDU6dsMYJYzYiyB63qXSXoNAAugHe6ispOyQ==',
        N'Ingeniería en Sistemas',
        N'Fines de semana'
    ),
    (
        N'Laura Vargas',
        N'laura@ejemplo.com',
        N'AQAAAAIAAYagAAAAEPmSoquhcB1bum3B9hJPzHRkMxG0zMw5f/nFba2NycKSve3+I4LF2UuX+eKdWIlj6A==',
        N'Diseño Digital',
        N'Mañanas'
    );
GO

-- Competencias de los usuarios.
INSERT INTO UsuarioCompetencias
    (UsuarioId, CompetenciaId, Nivel)
VALUES
    (1, 1, N'intermedio'),
    (1, 2, N'intermedio'),
    (2, 5, N'intermedio'),
    (2, 8, N'avanzado'),
    (3, 9, N'avanzado'),
    (3, 14, N'intermedio');
GO

-- Iniciativas de prueba.
INSERT INTO Iniciativas
(
    PropietarioId,
    Titulo,
    Tipo,
    Categoria,
    Resumen,
    Descripcion,
    Problema,
    Beneficiarios,
    MiembrosEstimados,
    Visibilidad,
    Estado
)
VALUES
(
    1,
    N'Plataforma de reciclaje',
    N'Proyecto',
    N'Tecnología',
    N'Plataforma para organizar actividades de reciclaje.',
    N'Desarrollar una aplicación web para coordinar campañas de reciclaje en las comunidades.',
    N'Falta de coordinación de las actividades de reciclaje.',
    N'Comunidades locales',
    5,
    N'publica',
    N'abierta'
),
(
    2,
    N'Huerta comunitaria',
    N'Proyecto',
    N'Medio ambiente',
    N'Promover la producción de alimentos en la comunidad.',
    N'Organizar una huerta comunitaria con participación de estudiantes y vecinos.',
    N'Pocos espacios para la agricultura comunitaria.',
    N'Familias de la comunidad',
    6,
    N'publica',
    N'abierta'
),
(
    3,
    N'Educación digital',
    N'Proyecto',
    N'Educación',
    N'Crear recursos educativos digitales.',
    N'Diseñar materiales digitales para apoyar el aprendizaje de los estudiantes.',
    N'Falta de recursos educativos accesibles.',
    N'Estudiantes',
    4,
    N'institucional',
    N'abierta'
),
(
    1,
    N'Aplicación de bienestar',
    N'Proyecto',
    N'Salud',
    N'Promover hábitos saludables.',
    N'Desarrollar una aplicación para registrar actividades y hábitos saludables.',
    N'Dificultad para mantener hábitos saludables.',
    N'Estudiantes universitarios',
    4,
    N'restringida',
    N'abierta'
),
(
    2,
    N'Análisis de datos comunitarios',
    N'Investigación',
    N'Tecnología',
    N'Analizar información de las comunidades.',
    N'Realizar un análisis de datos para identificar necesidades de las comunidades.',
    N'Falta de información organizada.',
    N'Organizaciones comunitarias',
    3,
    N'privada',
    N'abierta'
);
GO

-- Competencias requeridas por las iniciativas.
INSERT INTO IniciativaCompetencias
    (IniciativaId, CompetenciaId)
VALUES
    (1, 1),
    (1, 2),
    (2, 12),
    (2, 15),
    (3, 9),
    (3, 14),
    (4, 5),
    (4, 8),
    (5, 7),
    (5, 11);
GO

-- Etiquetas asociadas a las iniciativas.
INSERT INTO IniciativaEtiquetas
    (IniciativaId, EtiquetaId)
VALUES
    (1, 1),
    (1, 4),
    (2, 4),
    (2, 6),
    (3, 2),
    (3, 3),
    (4, 1),
    (4, 5),
    (5, 6),
    (5, 7);
GO

-- Solicitudes de participación.
INSERT INTO Solicitudes
(
    IniciativaId,
    UsuarioId,
    Motivo,
    Experiencia,
    Disponibilidad,
    Estado
)
VALUES
(
    1,
    2,
    N'Me interesa colaborar en el desarrollo de la plataforma.',
    N'Conocimientos de programación y bases de datos.',
    N'Fines de semana',
    N'pendiente'
),
(
    1,
    3,
    N'Quiero colaborar con el diseño de la aplicación.',
    N'Experiencia en diseño de interfaces.',
    N'Mañanas',
    N'aceptada'
),
(
    2,
    1,
    N'Me interesa participar en actividades comunitarias.',
    N'Experiencia trabajando en equipo.',
    N'Tardes',
    N'rechazada'
);
GO

-- Competencias de los solicitantes.
INSERT INTO SolicitudCompetencias
    (SolicitudId, CompetenciaId)
VALUES
    (1, 5),
    (1, 8),
    (2, 9),
    (2, 14),
    (3, 12),
    (3, 15);
GO

-- Incorporar a la usuaria cuya solicitud fue aceptada.
INSERT INTO IniciativaMiembros
    (IniciativaId, UsuarioId, Rol, Estado)
VALUES
    (1, 3, N'Integrante', N'activo');
GO