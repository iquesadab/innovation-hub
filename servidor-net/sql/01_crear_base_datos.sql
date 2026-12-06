-- Creación de la base de datos Innovation Hub.
-- Ejecutar una sola vez sobre una instancia nueva.

CREATE DATABASE InnovationHub;
GO

USE InnovationHub;
GO

/****** Object:  Table [dbo].[Competencias]    Script Date: 12/5/2026 12:36:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Competencias](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Etiquetas]    Script Date: 12/5/2026 12:36:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Etiquetas](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[IniciativaCompetencias]    Script Date: 12/5/2026 12:36:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[IniciativaCompetencias](
	[IniciativaId] [int] NOT NULL,
	[CompetenciaId] [int] NOT NULL,
 CONSTRAINT [PK_IniciativaCompetencias] PRIMARY KEY CLUSTERED 
(
	[IniciativaId] ASC,
	[CompetenciaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[IniciativaEtiquetas]    Script Date: 12/5/2026 12:36:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[IniciativaEtiquetas](
	[IniciativaId] [int] NOT NULL,
	[EtiquetaId] [int] NOT NULL,
 CONSTRAINT [PK_IniciativaEtiquetas] PRIMARY KEY CLUSTERED 
(
	[IniciativaId] ASC,
	[EtiquetaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[IniciativaMiembros]    Script Date: 12/5/2026 12:36:37 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[IniciativaMiembros](
	[IniciativaId] [int] NOT NULL,
	[UsuarioId] [int] NOT NULL,
	[Rol] [nvarchar](80) NULL,
	[FechaIncorporacion] [datetime2](7) NOT NULL,
	[Estado] [nvarchar](30) NOT NULL,
 CONSTRAINT [PK_IniciativaMiembros] PRIMARY KEY CLUSTERED 
(
	[IniciativaId] ASC,
	[UsuarioId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Iniciativas]    Script Date: 12/5/2026 12:36:37 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Iniciativas](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[PropietarioId] [int] NOT NULL,
	[Titulo] [nvarchar](150) NOT NULL,
	[Tipo] [nvarchar](60) NOT NULL,
	[Categoria] [nvarchar](100) NOT NULL,
	[Resumen] [nvarchar](500) NOT NULL,
	[Descripcion] [nvarchar](max) NOT NULL,
	[Problema] [nvarchar](3000) NULL,
	[Beneficiarios] [nvarchar](1000) NULL,
	[MiembrosEstimados] [int] NULL,
	[Visibilidad] [nvarchar](20) NOT NULL,
	[Estado] [nvarchar](20) NOT NULL,
	[FechaCreacion] [datetime2](7) NOT NULL,
	[FechaModificacion] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ProyectoMiembros]    Script Date: 12/5/2026 12:36:37 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ProyectoMiembros](
	[ProyectoId] [int] NOT NULL,
	[UsuarioId] [int] NOT NULL,
 CONSTRAINT [PK_ProyectoMiembros] PRIMARY KEY CLUSTERED 
(
	[ProyectoId] ASC,
	[UsuarioId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Proyectos]    Script Date: 12/5/2026 12:36:37 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Proyectos](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[IniciativaId] [int] NOT NULL,
	[PropietarioId] [int] NOT NULL,
	[Nombre] [nvarchar](150) NOT NULL,
	[Descripcion] [nvarchar](max) NOT NULL,
	[Objetivo] [nvarchar](1000) NOT NULL,
	[FechaInicio] [date] NOT NULL,
	[Estado] [nvarchar](30) NOT NULL,
	[RepositorioUrl] [nvarchar](300) NULL,
	[FechaCreacion] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[IniciativaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SolicitudCompetencias]    Script Date: 12/5/2026 12:36:37 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SolicitudCompetencias](
	[SolicitudId] [int] NOT NULL,
	[CompetenciaId] [int] NOT NULL,
 CONSTRAINT [PK_SolicitudCompetencias] PRIMARY KEY CLUSTERED 
(
	[SolicitudId] ASC,
	[CompetenciaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Solicitudes]    Script Date: 12/5/2026 12:36:37 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Solicitudes](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[IniciativaId] [int] NOT NULL,
	[UsuarioId] [int] NOT NULL,
	[Motivo] [nvarchar](1000) NOT NULL,
	[Experiencia] [nvarchar](1000) NULL,
	[Disponibilidad] [nvarchar](200) NOT NULL,
	[Estado] [nvarchar](20) NOT NULL,
	[FechaCreacion] [datetime2](7) NOT NULL,
	[FechaModificacion] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[UsuarioCompetencias]    Script Date: 12/5/2026 12:36:37 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UsuarioCompetencias](
	[UsuarioId] [int] NOT NULL,
	[CompetenciaId] [int] NOT NULL,
	[Nivel] [nvarchar](20) NULL,
 CONSTRAINT [PK_UsuarioCompetencias] PRIMARY KEY CLUSTERED 
(
	[UsuarioId] ASC,
	[CompetenciaId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Usuarios]    Script Date: 12/5/2026 12:36:37 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Usuarios](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [nvarchar](80) NOT NULL,
	[Correo] [nvarchar](120) NOT NULL,
	[ContrasenaHash] [nvarchar](255) NOT NULL,
	[Carrera] [nvarchar](100) NULL,
	[Disponibilidad] [nvarchar](200) NULL,
	[FechaCreacion] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Correo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Index [UX_Solicitudes_Pendientes]    Script Date: 12/5/2026 12:36:37 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_Solicitudes_Pendientes] ON [dbo].[Solicitudes]
(
	[IniciativaId] ASC,
	[UsuarioId] ASC
)
WHERE ([Estado]='pendiente')
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[IniciativaMiembros] ADD  DEFAULT (getdate()) FOR [FechaIncorporacion]
GO
ALTER TABLE [dbo].[IniciativaMiembros] ADD  DEFAULT ('activo') FOR [Estado]
GO
ALTER TABLE [dbo].[Iniciativas] ADD  CONSTRAINT [DF_Iniciativas_Estado]  DEFAULT ('abierta') FOR [Estado]
GO
ALTER TABLE [dbo].[Iniciativas] ADD  DEFAULT (getdate()) FOR [FechaCreacion]
GO
ALTER TABLE [dbo].[Iniciativas] ADD  DEFAULT (getdate()) FOR [FechaModificacion]
GO
ALTER TABLE [dbo].[Proyectos] ADD  DEFAULT ('planificacion') FOR [Estado]
GO
ALTER TABLE [dbo].[Proyectos] ADD  DEFAULT (getdate()) FOR [FechaCreacion]
GO
ALTER TABLE [dbo].[Solicitudes] ADD  DEFAULT ('pendiente') FOR [Estado]
GO
ALTER TABLE [dbo].[Solicitudes] ADD  DEFAULT (getdate()) FOR [FechaCreacion]
GO
ALTER TABLE [dbo].[Solicitudes] ADD  DEFAULT (getdate()) FOR [FechaModificacion]
GO
ALTER TABLE [dbo].[Usuarios] ADD  DEFAULT (getdate()) FOR [FechaCreacion]
GO
ALTER TABLE [dbo].[IniciativaCompetencias]  WITH CHECK ADD  CONSTRAINT [FK_IniciativaCompetencias_Competencias] FOREIGN KEY([CompetenciaId])
REFERENCES [dbo].[Competencias] ([Id])
GO
ALTER TABLE [dbo].[IniciativaCompetencias] CHECK CONSTRAINT [FK_IniciativaCompetencias_Competencias]
GO
ALTER TABLE [dbo].[IniciativaCompetencias]  WITH CHECK ADD  CONSTRAINT [FK_IniciativaCompetencias_Iniciativas] FOREIGN KEY([IniciativaId])
REFERENCES [dbo].[Iniciativas] ([Id])
GO
ALTER TABLE [dbo].[IniciativaCompetencias] CHECK CONSTRAINT [FK_IniciativaCompetencias_Iniciativas]
GO
ALTER TABLE [dbo].[IniciativaEtiquetas]  WITH CHECK ADD  CONSTRAINT [FK_IniciativaEtiquetas_Etiquetas] FOREIGN KEY([EtiquetaId])
REFERENCES [dbo].[Etiquetas] ([Id])
GO
ALTER TABLE [dbo].[IniciativaEtiquetas] CHECK CONSTRAINT [FK_IniciativaEtiquetas_Etiquetas]
GO
ALTER TABLE [dbo].[IniciativaEtiquetas]  WITH CHECK ADD  CONSTRAINT [FK_IniciativaEtiquetas_Iniciativas] FOREIGN KEY([IniciativaId])
REFERENCES [dbo].[Iniciativas] ([Id])
GO
ALTER TABLE [dbo].[IniciativaEtiquetas] CHECK CONSTRAINT [FK_IniciativaEtiquetas_Iniciativas]
GO
ALTER TABLE [dbo].[IniciativaMiembros]  WITH CHECK ADD  CONSTRAINT [FK_IniciativaMiembros_Iniciativas] FOREIGN KEY([IniciativaId])
REFERENCES [dbo].[Iniciativas] ([Id])
GO
ALTER TABLE [dbo].[IniciativaMiembros] CHECK CONSTRAINT [FK_IniciativaMiembros_Iniciativas]
GO
ALTER TABLE [dbo].[IniciativaMiembros]  WITH CHECK ADD  CONSTRAINT [FK_IniciativaMiembros_Usuarios] FOREIGN KEY([UsuarioId])
REFERENCES [dbo].[Usuarios] ([Id])
GO
ALTER TABLE [dbo].[IniciativaMiembros] CHECK CONSTRAINT [FK_IniciativaMiembros_Usuarios]
GO
ALTER TABLE [dbo].[Iniciativas]  WITH CHECK ADD  CONSTRAINT [FK_Iniciativas_Usuarios] FOREIGN KEY([PropietarioId])
REFERENCES [dbo].[Usuarios] ([Id])
GO
ALTER TABLE [dbo].[Iniciativas] CHECK CONSTRAINT [FK_Iniciativas_Usuarios]
GO
ALTER TABLE [dbo].[ProyectoMiembros]  WITH CHECK ADD  CONSTRAINT [FK_ProyectoMiembros_Proyectos] FOREIGN KEY([ProyectoId])
REFERENCES [dbo].[Proyectos] ([Id])
GO
ALTER TABLE [dbo].[ProyectoMiembros] CHECK CONSTRAINT [FK_ProyectoMiembros_Proyectos]
GO
ALTER TABLE [dbo].[ProyectoMiembros]  WITH CHECK ADD  CONSTRAINT [FK_ProyectoMiembros_Usuarios] FOREIGN KEY([UsuarioId])
REFERENCES [dbo].[Usuarios] ([Id])
GO
ALTER TABLE [dbo].[ProyectoMiembros] CHECK CONSTRAINT [FK_ProyectoMiembros_Usuarios]
GO
ALTER TABLE [dbo].[Proyectos]  WITH CHECK ADD  CONSTRAINT [FK_Proyectos_Iniciativas] FOREIGN KEY([IniciativaId])
REFERENCES [dbo].[Iniciativas] ([Id])
GO
ALTER TABLE [dbo].[Proyectos] CHECK CONSTRAINT [FK_Proyectos_Iniciativas]
GO
ALTER TABLE [dbo].[Proyectos]  WITH CHECK ADD  CONSTRAINT [FK_Proyectos_Usuarios] FOREIGN KEY([PropietarioId])
REFERENCES [dbo].[Usuarios] ([Id])
GO
ALTER TABLE [dbo].[Proyectos] CHECK CONSTRAINT [FK_Proyectos_Usuarios]
GO
ALTER TABLE [dbo].[SolicitudCompetencias]  WITH CHECK ADD  CONSTRAINT [FK_SolicitudCompetencias_Competencias] FOREIGN KEY([CompetenciaId])
REFERENCES [dbo].[Competencias] ([Id])
GO
ALTER TABLE [dbo].[SolicitudCompetencias] CHECK CONSTRAINT [FK_SolicitudCompetencias_Competencias]
GO
ALTER TABLE [dbo].[SolicitudCompetencias]  WITH CHECK ADD  CONSTRAINT [FK_SolicitudCompetencias_Solicitudes] FOREIGN KEY([SolicitudId])
REFERENCES [dbo].[Solicitudes] ([Id])
GO
ALTER TABLE [dbo].[SolicitudCompetencias] CHECK CONSTRAINT [FK_SolicitudCompetencias_Solicitudes]
GO
ALTER TABLE [dbo].[Solicitudes]  WITH CHECK ADD  CONSTRAINT [FK_Solicitudes_Iniciativas] FOREIGN KEY([IniciativaId])
REFERENCES [dbo].[Iniciativas] ([Id])
GO
ALTER TABLE [dbo].[Solicitudes] CHECK CONSTRAINT [FK_Solicitudes_Iniciativas]
GO
ALTER TABLE [dbo].[Solicitudes]  WITH CHECK ADD  CONSTRAINT [FK_Solicitudes_Usuarios] FOREIGN KEY([UsuarioId])
REFERENCES [dbo].[Usuarios] ([Id])
GO
ALTER TABLE [dbo].[Solicitudes] CHECK CONSTRAINT [FK_Solicitudes_Usuarios]
GO
ALTER TABLE [dbo].[UsuarioCompetencias]  WITH CHECK ADD  CONSTRAINT [FK_UsuarioCompetencias_Competencias] FOREIGN KEY([CompetenciaId])
REFERENCES [dbo].[Competencias] ([Id])
GO
ALTER TABLE [dbo].[UsuarioCompetencias] CHECK CONSTRAINT [FK_UsuarioCompetencias_Competencias]
GO
ALTER TABLE [dbo].[UsuarioCompetencias]  WITH CHECK ADD  CONSTRAINT [FK_UsuarioCompetencias_Usuarios] FOREIGN KEY([UsuarioId])
REFERENCES [dbo].[Usuarios] ([Id])
GO
ALTER TABLE [dbo].[UsuarioCompetencias] CHECK CONSTRAINT [FK_UsuarioCompetencias_Usuarios]
GO
ALTER TABLE [dbo].[IniciativaMiembros]  WITH CHECK ADD  CONSTRAINT [CK_IniciativaMiembros_Estado] CHECK  (([Estado]='inactivo' OR [Estado]='activo'))
GO
ALTER TABLE [dbo].[IniciativaMiembros] CHECK CONSTRAINT [CK_IniciativaMiembros_Estado]
GO
ALTER TABLE [dbo].[Iniciativas]  WITH CHECK ADD  CONSTRAINT [CK_Iniciativas_Estado] CHECK  (([Estado]='archivada' OR [Estado]='convertida' OR [Estado]='abierta'))
GO
ALTER TABLE [dbo].[Iniciativas] CHECK CONSTRAINT [CK_Iniciativas_Estado]
GO
ALTER TABLE [dbo].[Iniciativas]  WITH CHECK ADD  CONSTRAINT [CK_Iniciativas_MiembrosEstimados] CHECK  (([MiembrosEstimados] IS NULL OR [MiembrosEstimados]>(0)))
GO
ALTER TABLE [dbo].[Iniciativas] CHECK CONSTRAINT [CK_Iniciativas_MiembrosEstimados]
GO
ALTER TABLE [dbo].[Iniciativas]  WITH CHECK ADD  CONSTRAINT [CK_Iniciativas_Visibilidad] CHECK  (([Visibilidad]='privada' OR [Visibilidad]='restringida' OR [Visibilidad]='institucional' OR [Visibilidad]='publica'))
GO
ALTER TABLE [dbo].[Iniciativas] CHECK CONSTRAINT [CK_Iniciativas_Visibilidad]
GO
ALTER TABLE [dbo].[Proyectos]  WITH CHECK ADD  CONSTRAINT [CK_Proyectos_Estado] CHECK  (([Estado]='archivado' OR [Estado]='finalizado' OR [Estado]='pausado' OR [Estado]='en desarrollo' OR [Estado]='planificacion'))
GO
ALTER TABLE [dbo].[Proyectos] CHECK CONSTRAINT [CK_Proyectos_Estado]
GO
ALTER TABLE [dbo].[Solicitudes]  WITH CHECK ADD  CONSTRAINT [CK_Solicitudes_Estado] CHECK  (([Estado]='cancelada' OR [Estado]='rechazada' OR [Estado]='aceptada' OR [Estado]='pendiente'))
GO
ALTER TABLE [dbo].[Solicitudes] CHECK CONSTRAINT [CK_Solicitudes_Estado]
GO
ALTER TABLE [dbo].[UsuarioCompetencias]  WITH CHECK ADD  CONSTRAINT [CK_UsuarioCompetencias_Nivel] CHECK  (([Nivel] IS NULL OR ([Nivel]='avanzado' OR [Nivel]='intermedio' OR [Nivel]='basico')))
GO
ALTER TABLE [dbo].[UsuarioCompetencias] CHECK CONSTRAINT [CK_UsuarioCompetencias_Nivel]
GO
