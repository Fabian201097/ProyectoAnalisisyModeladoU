using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProyectoAnalisisyModelado.Data;
using ProyectoAnalisisyModelado.Services;
using Microsoft.Data.SqlClient;

namespace ProyectoAnalisisyModelado.Controllers;
public class InventarioSprint3Fila
{
    public int Id { get; set; }
    public string Codigo { get; set; }="";
    public string Nombre { get; set; }="";
    public string Categoria { get; set; }="";
    public string Unidad { get; set; }="";
    public int CategoriaId { get; set; }
    public short UnidadId { get; set; }
    public string Descripcion { get; set; }="";
    public decimal Stock { get; set; }
    public decimal Minimo { get; set; }
    public bool Activo { get; set; }
}
public class InventarioSprint3Opcion
{
    public int Id { get; set; }
    public string Nombre { get; set; }="";
    public int Factor { get; set; }
}
public class InventarioSprint3Movimiento
{
    public long Id { get; set; }
    public string Producto { get; set; }="";
    public string Tipo { get; set; }="";
    public int Factor { get; set; }
    public decimal Cantidad { get; set; }
    public DateTime Fecha { get; set; }
    public string Observacion { get; set; }="";
}
public class InventarioSprint3Vista
{
    public List<InventarioSprint3Fila> Productos { get; set; }=new();
    public List<InventarioSprint3Movimiento> Historial { get; set; }=new();
    public List<InventarioSprint3Opcion> Categorias { get; set; }=new();
    public List<InventarioSprint3Opcion> Unidades { get; set; }=new();
    public List<InventarioSprint3Opcion> Movimientos { get; set; }=new();
}

[Authorize(Roles="Administrador,Colaborador")]
public class InventarioSprint3Controller:Controller
{
    private readonly Sprint3Db _db;
    private readonly UserManager<IdentityUser> _users;
    public InventarioSprint3Controller(AppDbContext context,UserManager<IdentityUser> users){_db=new Sprint3Db(context);_users=users;}
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var modelo=new InventarioSprint3Vista();
        modelo.Productos=await _db.List(@"SELECT p.ProductoId,p.Codigo,p.Nombre,p.CategoriaProductoId,p.UnidadMedidaId,
          COALESCE(p.Descripcion,'') Descripcion,COALESCE(p.StockMinimo,0) Minimo,p.Activo,
          c.Nombre Categoria,u.Nombre Unidad,
          COALESCE(SUM(m.Cantidad*CAST(t.Factor AS decimal(18,3))),0) Stock
          FROM dbo.Producto p
          JOIN dbo.CategoriaProducto c ON c.CategoriaProductoId=p.CategoriaProductoId
          JOIN dbo.UnidadMedida u ON u.UnidadMedidaId=p.UnidadMedidaId
          LEFT JOIN dbo.MovimientoInventario m ON m.ProductoId=p.ProductoId
          LEFT JOIN dbo.TipoMovimientoInventario t ON t.TipoMovimientoInventarioId=m.TipoMovimientoInventarioId
          GROUP BY p.ProductoId,p.Codigo,p.Nombre,p.CategoriaProductoId,p.UnidadMedidaId,
            p.Descripcion,p.StockMinimo,p.Activo,c.Nombre,u.Nombre ORDER BY p.Nombre",
          r=>new InventarioSprint3Fila {Id=Sprint3Db.I(r,"ProductoId"),Codigo=Sprint3Db.S(r,"Codigo"),Nombre=Sprint3Db.S(r,"Nombre"),
            CategoriaId=Sprint3Db.I(r,"CategoriaProductoId"),UnidadId=Convert.ToInt16(r["UnidadMedidaId"]),
            Categoria=Sprint3Db.S(r,"Categoria"),Unidad=Sprint3Db.S(r,"Unidad"),Descripcion=Sprint3Db.S(r,"Descripcion"),
            Minimo=Sprint3Db.D(r,"Minimo"),Stock=Sprint3Db.D(r,"Stock"),Activo=Convert.ToBoolean(r["Activo"])});
        modelo.Categorias=await _db.List("SELECT CategoriaProductoId Id,Nombre FROM dbo.CategoriaProducto WHERE Activo=1 ORDER BY Nombre",
            r=>new InventarioSprint3Opcion{Id=Sprint3Db.I(r,"Id"),Nombre=Sprint3Db.S(r,"Nombre")});
        modelo.Unidades=await _db.List("SELECT UnidadMedidaId Id,Nombre FROM dbo.UnidadMedida WHERE Activo=1 ORDER BY Nombre",
            r=>new InventarioSprint3Opcion{Id=Sprint3Db.I(r,"Id"),Nombre=Sprint3Db.S(r,"Nombre")});
        modelo.Movimientos=await _db.List("SELECT TipoMovimientoInventarioId Id,Nombre,Factor FROM dbo.TipoMovimientoInventario WHERE Activo=1 AND Factor<>0 ORDER BY Nombre",
            r=>new InventarioSprint3Opcion{Id=Sprint3Db.I(r,"Id"),Nombre=Sprint3Db.S(r,"Nombre"),Factor=Convert.ToInt32(r["Factor"])});
        modelo.Historial=await _db.List(@"SELECT TOP 100 m.MovimientoInventarioId,m.Cantidad,m.FechaMovimiento,
            COALESCE(m.Observacion,'') Observacion,p.Nombre Producto,t.Nombre Tipo,t.Factor
          FROM dbo.MovimientoInventario m JOIN dbo.Producto p ON p.ProductoId=m.ProductoId
          JOIN dbo.TipoMovimientoInventario t ON t.TipoMovimientoInventarioId=m.TipoMovimientoInventarioId
          ORDER BY m.FechaMovimiento DESC,m.MovimientoInventarioId DESC",
          r=>new InventarioSprint3Movimiento{Id=Sprint3Db.L(r,"MovimientoInventarioId"),
            Cantidad=Sprint3Db.D(r,"Cantidad"),Fecha=Sprint3Db.Dt(r,"FechaMovimiento"),
            Observacion=Sprint3Db.S(r,"Observacion"),Producto=Sprint3Db.S(r,"Producto"),Tipo=Sprint3Db.S(r,"Tipo"),Factor=Sprint3Db.I(r,"Factor")});
        return View(modelo);
    }

    [HttpPost,ValidateAntiForgeryToken,Authorize(Roles="Administrador")]
    public async Task<IActionResult> Guardar(int id,int categoriaId,short unidadId,string codigo,string nombre,string? descripcion,decimal minimo,bool activo=true)
    {
        if(categoriaId<=0||unidadId<=0||string.IsNullOrWhiteSpace(codigo)||codigo.Length>50||string.IsNullOrWhiteSpace(nombre)||nombre.Length>150||
           (descripcion?.Length??0)>500||minimo<0||minimo>100000000)
        {TempData["S3Error"]="Revisá los datos del producto.";return RedirectToAction(nameof(Index));}
        int validos=await _db.Scalar<int>(@"SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.CategoriaProducto WHERE CategoriaProductoId=@cat AND Activo=1)
          AND EXISTS(SELECT 1 FROM dbo.UnidadMedida WHERE UnidadMedidaId=@uni AND Activo=1) THEN 1 ELSE 0 END",
          Sprint3Db.P("@cat",categoriaId),Sprint3Db.P("@uni",unidadId));
        if(validos!=1){TempData["S3Error"]="Categoría o unidad inexistente.";return RedirectToAction(nameof(Index));}
        int repetido=await _db.Scalar<int>("SELECT COUNT(*) FROM dbo.Producto WHERE Codigo=@codigo AND ProductoId<>@id",
            Sprint3Db.P("@codigo",codigo.Trim()),Sprint3Db.P("@id",id));
        if(repetido>0){TempData["S3Error"]="Ya existe un producto con ese código.";return RedirectToAction(nameof(Index));}
        if(id==0)
        {
            await _db.Run(@"INSERT dbo.Producto(CategoriaProductoId,UnidadMedidaId,Codigo,Nombre,Descripcion,StockMinimo,EsVendible,Activo,FechaCreacion)
              VALUES(@cat,@uni,@codigo,@nombre,@desc,@min,0,1,SYSDATETIME())",
              Sprint3Db.P("@cat",categoriaId),Sprint3Db.P("@uni",unidadId),Sprint3Db.P("@codigo",codigo.Trim()),
              Sprint3Db.P("@nombre",nombre.Trim()),Sprint3Db.P("@desc",descripcion?.Trim()),Sprint3Db.P("@min",minimo));
        }
        else
        {
            int changed=await _db.Run(@"UPDATE dbo.Producto SET CategoriaProductoId=@cat,UnidadMedidaId=@uni,Codigo=@codigo,
              Nombre=@nombre,Descripcion=@desc,StockMinimo=@min,Activo=@activo,FechaModificacion=SYSDATETIME()
              WHERE ProductoId=@id",
              Sprint3Db.P("@id",id),Sprint3Db.P("@cat",categoriaId),Sprint3Db.P("@uni",unidadId),Sprint3Db.P("@codigo",codigo.Trim()),
              Sprint3Db.P("@nombre",nombre.Trim()),Sprint3Db.P("@desc",descripcion?.Trim()),Sprint3Db.P("@min",minimo),Sprint3Db.P("@activo",activo));
            if(changed==0)return NotFound();
        }
        TempData["S3Ok"]="Producto guardado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost,ValidateAntiForgeryToken,Authorize(Roles="Administrador")]
    public async Task<IActionResult> Movimiento(int id,byte tipoId,decimal cantidad,string? observacion)
    {
        if(id<=0||cantidad<=0||cantidad>100000000||(observacion?.Length??0)>500)
        {TempData["S3Error"]="Cantidad o producto inválido.";return RedirectToAction(nameof(Index));}
        // El bloqueo de actualización del producto serializa salidas concurrentes y evita stock negativo.
        var sql=@"SET XACT_ABORT ON; BEGIN TRY
            BEGIN TRAN;
            IF NOT EXISTS(SELECT 1 FROM dbo.Producto WITH(UPDLOCK,HOLDLOCK) WHERE ProductoId=@id AND Activo=1)
              THROW 51001,'Producto no disponible.',1;
            DECLARE @factor smallint=(SELECT Factor FROM dbo.TipoMovimientoInventario WHERE TipoMovimientoInventarioId=@tipo AND Activo=1);
            IF @factor IS NULL OR @factor=0 THROW 51002,'Tipo de movimiento inválido.',1;
            DECLARE @stock decimal(28,3)=(SELECT COALESCE(SUM(m.Cantidad*CAST(t.Factor AS decimal(18,3))),0)
              FROM dbo.MovimientoInventario m JOIN dbo.TipoMovimientoInventario t ON t.TipoMovimientoInventarioId=m.TipoMovimientoInventarioId
              WHERE m.ProductoId=@id);
            IF (@stock+@cantidad*@factor)<0 THROW 51003,'Existencias insuficientes.',1;
            INSERT dbo.MovimientoInventario(ProductoId,TipoMovimientoInventarioId,Cantidad,FechaMovimiento,Observacion,UsuarioId)
              VALUES(@id,@tipo,@cantidad,SYSDATETIME(),@obs,@usuario);
            COMMIT; END TRY BEGIN CATCH IF @@TRANCOUNT>0 ROLLBACK; THROW; END CATCH";
        try{
            await _db.Run(sql,Sprint3Db.P("@id",id),Sprint3Db.P("@tipo",tipoId),Sprint3Db.P("@cantidad",cantidad),
              Sprint3Db.P("@obs",observacion?.Trim()),Sprint3Db.P("@usuario",_users.GetUserId(User)));
            TempData["S3Ok"]="Movimiento registrado en el historial.";
        }catch(SqlException ex) when(ex.Number is 51001 or 51002 or 51003){TempData["S3Error"]=ex.Message;}
        return RedirectToAction(nameof(Index));
    }
    [HttpPost,ValidateAntiForgeryToken,Authorize(Roles="Administrador")]
    public async Task<IActionResult> CrearCategoria(string nombre, string? descripcion)
    {
        nombre = nombre?.Trim() ?? "";
        if (nombre.Length is < 2 or > 100 || (descripcion?.Length ?? 0) > 300)
        { TempData["S3Error"] = "La categoría debe tener de 2 a 100 caracteres."; return RedirectToAction(nameof(Index)); }
        if (await _db.Scalar<int>("SELECT COUNT(*) FROM dbo.CategoriaProducto WHERE Nombre=@nombre",
              Sprint3Db.P("@nombre",nombre)) > 0)
        { TempData["S3Error"] = "Ya existe una categoría con ese nombre."; return RedirectToAction(nameof(Index)); }
        await _db.Run("INSERT dbo.CategoriaProducto(Nombre,Descripcion,Activo) VALUES(@nombre,@desc,1)",
            Sprint3Db.P("@nombre",nombre), Sprint3Db.P("@desc",descripcion?.Trim()));
        TempData["S3Ok"] = "Categoría creada. Ya podés seleccionarla al registrar el producto.";
        return RedirectToAction(nameof(Index), new { ancla="nuevo-producto" });
    }

    [HttpPost,ValidateAntiForgeryToken,Authorize(Roles="Administrador")]
    public async Task<IActionResult> CrearUnidad(string codigo, string nombre, bool permiteDecimales)
    {
        codigo = codigo?.Trim().ToUpperInvariant() ?? "";
        nombre = nombre?.Trim() ?? "";
        if(codigo.Length is < 1 or > 20 || nombre.Length is < 2 or > 100)
        { TempData["S3Error"]="Código o nombre de unidad inválido."; return RedirectToAction(nameof(Index)); }
        if(await _db.Scalar<int>("SELECT COUNT(*) FROM dbo.UnidadMedida WHERE Codigo=@codigo",Sprint3Db.P("@codigo",codigo))>0)
        { TempData["S3Error"]="Ya existe una unidad con ese código."; return RedirectToAction(nameof(Index)); }
        await _db.Run("INSERT dbo.UnidadMedida(Codigo,Nombre,PermiteDecimales,Activo) VALUES(@codigo,@nombre,@decimal,1)",
          Sprint3Db.P("@codigo",codigo),Sprint3Db.P("@nombre",nombre),Sprint3Db.P("@decimal",permiteDecimales));
        TempData["S3Ok"]="Unidad registrada.";
        return RedirectToAction(nameof(Index));
    }

}
