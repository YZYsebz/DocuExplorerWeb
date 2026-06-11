using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocuExplorerWeb.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccionesHistorial",
                columns: table => new
                {
                    IdAccionHistorial = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreAccion = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccionesHistorial", x => x.IdAccionHistorial);
                });

            migrationBuilder.CreateTable(
                name: "EstadosDocumento",
                columns: table => new
                {
                    IdEstadoDocumento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreEstado = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosDocumento", x => x.IdEstadoDocumento);
                });

            migrationBuilder.CreateTable(
                name: "Etiquetas",
                columns: table => new
                {
                    IdEtiqueta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreEtiqueta = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Descripcion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etiquetas", x => x.IdEtiqueta);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    IdRol = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreRol = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.IdRol);
                });

            migrationBuilder.CreateTable(
                name: "TiposDocumento",
                columns: table => new
                {
                    IdTipoDocumento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreTipo = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Extension = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    MimeType = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Icono = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposDocumento", x => x.IdTipoDocumento);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRol = table.Column<int>(type: "int", nullable: false),
                    NombreUsuario = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.IdUsuario);
                    table.ForeignKey(
                        name: "FK_Usuarios_Roles_IdRol",
                        column: x => x.IdRol,
                        principalTable: "Roles",
                        principalColumn: "IdRol",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Carpetas",
                columns: table => new
                {
                    IdCarpeta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCarpetaPadre = table.Column<int>(type: "int", nullable: true),
                    IdUsuarioCreador = table.Column<int>(type: "int", nullable: false),
                    NombreCarpeta = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carpetas", x => x.IdCarpeta);
                    table.CheckConstraint("CK_Carpetas_NoAutoReferencia", "[IdCarpetaPadre] IS NULL OR [IdCarpetaPadre] <> [IdCarpeta]");
                    table.ForeignKey(
                        name: "FK_Carpetas_Carpetas_IdCarpetaPadre",
                        column: x => x.IdCarpetaPadre,
                        principalTable: "Carpetas",
                        principalColumn: "IdCarpeta",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Carpetas_Usuarios_IdUsuarioCreador",
                        column: x => x.IdUsuarioCreador,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Documentos",
                columns: table => new
                {
                    IdDocumento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCarpeta = table.Column<int>(type: "int", nullable: false),
                    IdTipoDocumento = table.Column<int>(type: "int", nullable: false),
                    IdEstadoDocumento = table.Column<int>(type: "int", nullable: false),
                    IdUsuarioCreador = table.Column<int>(type: "int", nullable: false),
                    Titulo = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NombreOriginalArchivo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaEliminacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documentos", x => x.IdDocumento);
                    table.ForeignKey(
                        name: "FK_Documentos_Carpetas_IdCarpeta",
                        column: x => x.IdCarpeta,
                        principalTable: "Carpetas",
                        principalColumn: "IdCarpeta",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Documentos_EstadosDocumento_IdEstadoDocumento",
                        column: x => x.IdEstadoDocumento,
                        principalTable: "EstadosDocumento",
                        principalColumn: "IdEstadoDocumento",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Documentos_TiposDocumento_IdTipoDocumento",
                        column: x => x.IdTipoDocumento,
                        principalTable: "TiposDocumento",
                        principalColumn: "IdTipoDocumento",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Documentos_Usuarios_IdUsuarioCreador",
                        column: x => x.IdUsuarioCreador,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DocumentoArchivos",
                columns: table => new
                {
                    IdDocumentoArchivo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdDocumento = table.Column<int>(type: "int", nullable: false),
                    RutaFisica = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    NombreGuardado = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Extension = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TamanioBytes = table.Column<long>(type: "bigint", nullable: false),
                    HashArchivo = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    FechaCarga = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ContenidoTextoExtraido = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentoArchivos", x => x.IdDocumentoArchivo);
                    table.CheckConstraint("CK_DocumentoArchivo_Tamanio", "[TamanioBytes] > 0");
                    table.ForeignKey(
                        name: "FK_DocumentoArchivos_Documentos_IdDocumento",
                        column: x => x.IdDocumento,
                        principalTable: "Documentos",
                        principalColumn: "IdDocumento",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DocumentoEtiquetas",
                columns: table => new
                {
                    IdDocumento = table.Column<int>(type: "int", nullable: false),
                    IdEtiqueta = table.Column<int>(type: "int", nullable: false),
                    FechaAsignacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentoEtiquetas", x => new { x.IdDocumento, x.IdEtiqueta });
                    table.ForeignKey(
                        name: "FK_DocumentoEtiquetas_Documentos_IdDocumento",
                        column: x => x.IdDocumento,
                        principalTable: "Documentos",
                        principalColumn: "IdDocumento",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DocumentoEtiquetas_Etiquetas_IdEtiqueta",
                        column: x => x.IdEtiqueta,
                        principalTable: "Etiquetas",
                        principalColumn: "IdEtiqueta",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HistorialDocumentos",
                columns: table => new
                {
                    IdHistorial = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    IdDocumento = table.Column<int>(type: "int", nullable: true),
                    IdCarpeta = table.Column<int>(type: "int", nullable: true),
                    IdEtiqueta = table.Column<int>(type: "int", nullable: true),
                    IdAccionHistorial = table.Column<int>(type: "int", nullable: false),
                    FechaAccion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DescripcionAccion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ValorAnterior = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ValorNuevo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialDocumentos", x => x.IdHistorial);
                    table.ForeignKey(
                        name: "FK_HistorialDocumentos_AccionesHistorial_IdAccionHistorial",
                        column: x => x.IdAccionHistorial,
                        principalTable: "AccionesHistorial",
                        principalColumn: "IdAccionHistorial",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialDocumentos_Carpetas_IdCarpeta",
                        column: x => x.IdCarpeta,
                        principalTable: "Carpetas",
                        principalColumn: "IdCarpeta",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_HistorialDocumentos_Documentos_IdDocumento",
                        column: x => x.IdDocumento,
                        principalTable: "Documentos",
                        principalColumn: "IdDocumento",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_HistorialDocumentos_Etiquetas_IdEtiqueta",
                        column: x => x.IdEtiqueta,
                        principalTable: "Etiquetas",
                        principalColumn: "IdEtiqueta",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_HistorialDocumentos_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccionesHistorial_NombreAccion",
                table: "AccionesHistorial",
                column: "NombreAccion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Carpetas_IdCarpetaPadre_NombreCarpeta",
                table: "Carpetas",
                columns: new[] { "IdCarpetaPadre", "NombreCarpeta" },
                unique: true,
                filter: "[Activa] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Carpetas_IdUsuarioCreador",
                table: "Carpetas",
                column: "IdUsuarioCreador");

            migrationBuilder.CreateIndex(
                name: "IX_Carpetas_NombreCarpeta",
                table: "Carpetas",
                column: "NombreCarpeta");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentoArchivos_HashArchivo",
                table: "DocumentoArchivos",
                column: "HashArchivo");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentoArchivos_IdDocumento",
                table: "DocumentoArchivos",
                column: "IdDocumento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentoEtiquetas_IdEtiqueta",
                table: "DocumentoEtiquetas",
                column: "IdEtiqueta");

            migrationBuilder.CreateIndex(
                name: "IX_Documentos_IdCarpeta",
                table: "Documentos",
                column: "IdCarpeta");

            migrationBuilder.CreateIndex(
                name: "IX_Documentos_IdCarpeta_Titulo",
                table: "Documentos",
                columns: new[] { "IdCarpeta", "Titulo" },
                unique: true,
                filter: "[Activo] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Documentos_IdEstadoDocumento",
                table: "Documentos",
                column: "IdEstadoDocumento");

            migrationBuilder.CreateIndex(
                name: "IX_Documentos_IdTipoDocumento",
                table: "Documentos",
                column: "IdTipoDocumento");

            migrationBuilder.CreateIndex(
                name: "IX_Documentos_IdUsuarioCreador",
                table: "Documentos",
                column: "IdUsuarioCreador");

            migrationBuilder.CreateIndex(
                name: "IX_Documentos_Titulo",
                table: "Documentos",
                column: "Titulo");

            migrationBuilder.CreateIndex(
                name: "IX_EstadosDocumento_NombreEstado",
                table: "EstadosDocumento",
                column: "NombreEstado",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Etiquetas_NombreEtiqueta",
                table: "Etiquetas",
                column: "NombreEtiqueta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HistorialDocumentos_FechaAccion",
                table: "HistorialDocumentos",
                column: "FechaAccion");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialDocumentos_IdAccionHistorial",
                table: "HistorialDocumentos",
                column: "IdAccionHistorial");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialDocumentos_IdCarpeta",
                table: "HistorialDocumentos",
                column: "IdCarpeta");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialDocumentos_IdDocumento",
                table: "HistorialDocumentos",
                column: "IdDocumento");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialDocumentos_IdEtiqueta",
                table: "HistorialDocumentos",
                column: "IdEtiqueta");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialDocumentos_IdUsuario",
                table: "HistorialDocumentos",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_NombreRol",
                table: "Roles",
                column: "NombreRol",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TiposDocumento_Extension",
                table: "TiposDocumento",
                column: "Extension",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Correo",
                table: "Usuarios",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_IdRol",
                table: "Usuarios",
                column: "IdRol");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DocumentoArchivos");

            migrationBuilder.DropTable(
                name: "DocumentoEtiquetas");

            migrationBuilder.DropTable(
                name: "HistorialDocumentos");

            migrationBuilder.DropTable(
                name: "AccionesHistorial");

            migrationBuilder.DropTable(
                name: "Documentos");

            migrationBuilder.DropTable(
                name: "Etiquetas");

            migrationBuilder.DropTable(
                name: "Carpetas");

            migrationBuilder.DropTable(
                name: "EstadosDocumento");

            migrationBuilder.DropTable(
                name: "TiposDocumento");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
