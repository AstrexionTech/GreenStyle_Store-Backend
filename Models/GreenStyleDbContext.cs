using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GreenStyle_Store_Backend.Models;

public partial class GreenStyleDbContext : DbContext
{
    public GreenStyleDbContext()
    {
    }

    public GreenStyleDbContext(DbContextOptions<GreenStyleDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Carrito> Carritos { get; set; }

    public virtual DbSet<CarritoProducto> CarritoProductos { get; set; }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Comuna> Comunas { get; set; }

    public virtual DbSet<DetallePedido> DetallePedidos { get; set; }

    public virtual DbSet<Devolucion> Devoluciones { get; set; }

    public virtual DbSet<Direccion> Direcciones { get; set; }

    public virtual DbSet<EmpresaEnvio> EmpresaEnvios { get; set; }

    public virtual DbSet<EstadoDevolucion> EstadoDevolucions { get; set; }

    public virtual DbSet<EstadoPago> EstadoPagos { get; set; }

    public virtual DbSet<EstadoPedido> EstadoPedidos { get; set; }

    public virtual DbSet<EstadoProducto> EstadoProductos { get; set; }

    public virtual DbSet<MetodoPago> MetodoPagos { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<Pedido> Pedidos { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Region> Regions { get; set; }

    public virtual DbSet<RolUsuario> RolUsuarios { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Carrito>(entity =>
        {
            entity.HasKey(e => e.IdCarrito).HasName("PK__CARRITO__83A2AD9C0F68EC5F");

            entity.ToTable("CARRITO");

            entity.Property(e => e.IdCarrito).HasColumnName("id_carrito");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Carritos)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Carrito_Usuario");
        });

        modelBuilder.Entity<CarritoProducto>(entity =>
        {
            entity.HasKey(e => e.IdCarritoProducto).HasName("PK__CARRITO___EDBECB436E7420C4");

            entity.ToTable("CARRITO_PRODUCTO");

            entity.Property(e => e.IdCarritoProducto).HasColumnName("id_carrito_producto");
            entity.Property(e => e.Cantidad)
                .HasDefaultValue(1)
                .HasColumnName("cantidad");
            entity.Property(e => e.IdCarrito).HasColumnName("id_carrito");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");

            entity.HasOne(d => d.IdCarritoNavigation).WithMany(p => p.CarritoProductos)
                .HasForeignKey(d => d.IdCarrito)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CarProd_Carrito");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.CarritoProductos)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CarProd_Producto");
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("PK__CATEGORI__CD54BC5A54E67F2F");

            entity.ToTable("CATEGORIA");

            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Comuna>(entity =>
        {
            entity.HasKey(e => e.IdComuna).HasName("PK__COMUNA__B9653FA03A729021");

            entity.ToTable("COMUNA");

            entity.Property(e => e.IdComuna).HasColumnName("id_comuna");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.IdRegion).HasColumnName("id_region");

            entity.HasOne(d => d.IdRegionNavigation).WithMany(p => p.Comunas)
                .HasForeignKey(d => d.IdRegion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Comuna_Region");
        });

        modelBuilder.Entity<DetallePedido>(entity =>
        {
            entity.HasKey(e => e.IdDetallePedido).HasName("PK__DETALLE___C08768CF53848FD4");

            entity.ToTable("DETALLE_PEDIDO");

            entity.Property(e => e.IdDetallePedido).HasColumnName("id_detalle_pedido");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.IdPedido).HasColumnName("id_pedido");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.PrecioUnitario).HasColumnName("precio_unitario");

            entity.HasOne(d => d.IdPedidoNavigation).WithMany(p => p.DetallePedidos)
                .HasForeignKey(d => d.IdPedido)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetPedido_Pedido");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.DetallePedidos)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetPedido_Producto");
        });

        modelBuilder.Entity<Devolucion>(entity =>
        {
            entity.HasKey(e => e.IdDevolucion).HasName("PK__DEVOLUCI__0BBAEF8D337C4D58");

            entity.ToTable("DEVOLUCIONES");

            entity.Property(e => e.IdDevolucion).HasColumnName("id_devolucion");
            entity.Property(e => e.ComentarioSoporte)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("comentario_soporte");
            entity.Property(e => e.FechaSolicitud)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_solicitud");
            entity.Property(e => e.IdEstDevolucion).HasColumnName("id_est_devolucion");
            entity.Property(e => e.IdPedido).HasColumnName("id_pedido");
            entity.Property(e => e.Motivo)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("motivo");

            entity.HasOne(d => d.IdEstDevolucionNavigation).WithMany(p => p.Devoluciones)
                .HasForeignKey(d => d.IdEstDevolucion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Devolucion_Estado");

            entity.HasOne(d => d.IdPedidoNavigation).WithMany(p => p.Devoluciones)
                .HasForeignKey(d => d.IdPedido)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Devolucion_Pedido");
        });

        modelBuilder.Entity<Direccion>(entity =>
        {
            entity.HasKey(e => e.IdDireccion).HasName("PK__DIRECCIO__25C35D0769AD1955");

            entity.ToTable("DIRECCION");

            entity.Property(e => e.IdDireccion).HasColumnName("id_direccion");
            entity.Property(e => e.CodigoPostal).HasColumnName("codigo_postal");
            entity.Property(e => e.Direccion1)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("direccion");
            entity.Property(e => e.IdComuna).HasColumnName("id_comuna");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");

            entity.HasOne(d => d.IdComunaNavigation).WithMany(p => p.Direccions)
                .HasForeignKey(d => d.IdComuna)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Direccion_Comuna");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Direccions)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Direccion_Usuario");
        });

        modelBuilder.Entity<EmpresaEnvio>(entity =>
        {
            entity.HasKey(e => e.IdEmpresa).HasName("PK__EMPRESA___4A0B7E2CF2C68004");

            entity.ToTable("EMPRESA_ENVIO");

            entity.Property(e => e.IdEmpresa).HasColumnName("id_empresa");
            entity.Property(e => e.NombreEmpresa)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("nombre_empresa");
        });

        modelBuilder.Entity<EstadoDevolucion>(entity =>
        {
            entity.HasKey(e => e.IdEstDevolucion).HasName("PK__ESTADO_D__DEBFA242C09D13C1");

            entity.ToTable("ESTADO_DEVOLUCION");

            entity.Property(e => e.IdEstDevolucion).HasColumnName("id_est_devolucion");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descripcion");
        });

        modelBuilder.Entity<EstadoPago>(entity =>
        {
            entity.HasKey(e => e.IdEstPago).HasName("PK__ESTADO_P__B720C2406E8C70B0");

            entity.ToTable("ESTADO_PAGO");

            entity.Property(e => e.IdEstPago).HasColumnName("id_est_pago");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descripcion");
        });

        modelBuilder.Entity<EstadoPedido>(entity =>
        {
            entity.HasKey(e => e.IdEstPedido).HasName("PK__ESTADO_P__997B873CD6B37752");

            entity.ToTable("ESTADO_PEDIDO");

            entity.Property(e => e.IdEstPedido).HasColumnName("id_est_pedido");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descripcion");
        });

        modelBuilder.Entity<EstadoProducto>(entity =>
        {
            entity.HasKey(e => e.IdEstProducto).HasName("PK__ESTADO_P__366805CE6A6AD1FC");

            entity.ToTable("ESTADO_PRODUCTO");

            entity.Property(e => e.IdEstProducto).HasColumnName("id_est_producto");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descripcion");
        });

        modelBuilder.Entity<MetodoPago>(entity =>
        {
            entity.HasKey(e => e.IdMetodoPago).HasName("PK__METODO_P__85BE0EBC4D2AC1DB");

            entity.ToTable("METODO_PAGO");

            entity.Property(e => e.IdMetodoPago).HasColumnName("id_metodo_pago");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descripcion");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.IdPago).HasName("PK__PAGO__0941B074337EB963");

            entity.ToTable("PAGO");

            entity.HasIndex(e => e.IdPedido, "UQ__PAGO__6FF01488B9EB026E").IsUnique();

            entity.Property(e => e.IdPago).HasColumnName("id_pago");
            entity.Property(e => e.FechaPago)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_pago");
            entity.Property(e => e.IdEstPago).HasColumnName("id_est_pago");
            entity.Property(e => e.IdMetodoPago).HasColumnName("id_metodo_pago");
            entity.Property(e => e.IdPedido).HasColumnName("id_pedido");
            entity.Property(e => e.Monto).HasColumnName("monto");
            entity.Property(e => e.ReferenciaExterna)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("referencia_externa");

            entity.HasOne(d => d.IdEstPagoNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdEstPago)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pago_Estado");

            entity.HasOne(d => d.IdMetodoPagoNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdMetodoPago)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pago_Metodo");

            entity.HasOne(d => d.IdPedidoNavigation).WithOne(p => p.Pago)
                .HasForeignKey<Pago>(d => d.IdPedido)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pago_Pedido");
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.IdPedido).HasName("PK__PEDIDO__6FF014890E640F4A");

            entity.ToTable("PEDIDO");

            entity.Property(e => e.IdPedido).HasColumnName("id_pedido");
            entity.Property(e => e.FechaPedido)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_pedido");
            entity.Property(e => e.IdEmpresa).HasColumnName("id_empresa");
            entity.Property(e => e.IdEstPedido).HasColumnName("id_est_pedido");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.NumeroSeguimiento)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("numero_seguimiento");
            entity.Property(e => e.PuntosGanados)
                .HasDefaultValue(0)
                .HasColumnName("puntos_ganados");
            entity.Property(e => e.PuntosUsados)
                .HasDefaultValue(0)
                .HasColumnName("puntos_usados");
            entity.Property(e => e.TotalPedido).HasColumnName("total_pedido");

            entity.HasOne(d => d.IdEmpresaNavigation).WithMany(p => p.Pedidos)
                .HasForeignKey(d => d.IdEmpresa)
                .HasConstraintName("FK_Pedido_Empresa");

            entity.HasOne(d => d.IdEstPedidoNavigation).WithMany(p => p.Pedidos)
                .HasForeignKey(d => d.IdEstPedido)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pedido_Estado");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Pedidos)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pedido_Usuario");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable(tb => tb.HasTrigger("trg_ActualizarEstadoPorStock"));

            entity.HasKey(e => e.IdProducto).HasName("PK__PRODUCTO__FF341C0D7ACD978D");

            entity.ToTable("PRODUCTO");

            entity.HasIndex(e => e.Sku, "UQ__PRODUCTO__DDDF4BE7325E578B").IsUnique();

            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.IdEstProducto).HasColumnName("id_est_producto");
            entity.Property(e => e.ImagenUrl)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("imagen_url");
            entity.Property(e => e.Nombre)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Precio).HasColumnName("precio");
            entity.Property(e => e.Sku)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("sku");
            entity.Property(e => e.Stock).HasColumnName("stock");

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Producto_Categoria");

            entity.HasOne(d => d.IdEstProductoNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdEstProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Producto_Estado");
        });

        modelBuilder.Entity<Region>(entity =>
        {
            entity.HasKey(e => e.IdRegion).HasName("PK__REGION__3CEC6B52DAC80C13");

            entity.ToTable("REGION");

            entity.Property(e => e.IdRegion).HasColumnName("id_region");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descripcion");
        });

        modelBuilder.Entity<RolUsuario>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__ROL_USUA__6ABCB5E0A6885D07");

            entity.ToTable("ROL_USUARIO");

            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descripcion");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__USUARIO__4E3E04AD6C9F2797");

            entity.ToTable("USUARIO");

            entity.HasIndex(e => e.Email, "UQ__USUARIO__AB6E61641C33C849").IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Apellido)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("apellido");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.Nombre)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.PuntosCliente)
                .HasDefaultValue(0)
                .HasColumnName("puntos_cliente");
            entity.Property(e => e.RutUsuario)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("rut_usuario");
            entity.Property(e => e.Telefono).HasColumnName("telefono");

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdRol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuario_Rol");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
