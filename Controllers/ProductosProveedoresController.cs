using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCCRUD.Models;

namespace MVCCRUD.Controllers
{
    public class ProductosProveedoresController : Controller
    {
        private readonly MvccrudContext _context;

        public ProductosProveedoresController(MvccrudContext context)
        {
            _context = context;
        }

        // GET: ProductosProveedores
        public async Task<IActionResult> Index()
        {
            var mvccrudContext = _context.ProductosProveedores.Include(p => p.Pedido).Include(p => p.Producto);
            return View(await mvccrudContext.ToListAsync());
        }

        // GET: ProductosProveedores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productosProveedore = await _context.ProductosProveedores
                .Include(p => p.Pedido)
                .Include(p => p.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (productosProveedore == null)
            {
                return NotFound();
            }

            return View(productosProveedore);
        }

        // GET: ProductosProveedores/Create
        public IActionResult Create()
        {
            ViewData["PedidoId"] = new SelectList(_context.PedidosProveedores, "Id", "Id");
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Id");
            return View();
        }

        // POST: ProductosProveedores/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,PedidoId,ProductoId,Cantidad,PrecioUnitario")] ProductosProveedore productosProveedore)
        {
            if (ModelState.IsValid)
            {
                _context.Add(productosProveedore);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PedidoId"] = new SelectList(_context.PedidosProveedores, "Id", "Id", productosProveedore.PedidoId);
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Id", productosProveedore.ProductoId);
            return View(productosProveedore);
        }

        // GET: ProductosProveedores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productosProveedore = await _context.ProductosProveedores.FindAsync(id);
            if (productosProveedore == null)
            {
                return NotFound();
            }
            ViewData["PedidoId"] = new SelectList(_context.PedidosProveedores, "Id", "Id", productosProveedore.PedidoId);
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Id", productosProveedore.ProductoId);
            return View(productosProveedore);
        }

        // POST: ProductosProveedores/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PedidoId,ProductoId,Cantidad,PrecioUnitario")] ProductosProveedore productosProveedore)
        {
            if (id != productosProveedore.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(productosProveedore);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductosProveedoreExists(productosProveedore.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["PedidoId"] = new SelectList(_context.PedidosProveedores, "Id", "Id", productosProveedore.PedidoId);
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Id", productosProveedore.ProductoId);
            return View(productosProveedore);
        }

        // GET: ProductosProveedores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productosProveedore = await _context.ProductosProveedores
                .Include(p => p.Pedido)
                .Include(p => p.Producto)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (productosProveedore == null)
            {
                return NotFound();
            }

            return View(productosProveedore);
        }

        // POST: ProductosProveedores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var productosProveedore = await _context.ProductosProveedores.FindAsync(id);
            if (productosProveedore != null)
            {
                _context.ProductosProveedores.Remove(productosProveedore);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductosProveedoreExists(int id)
        {
            return _context.ProductosProveedores.Any(e => e.Id == id);
        }
    }
}
