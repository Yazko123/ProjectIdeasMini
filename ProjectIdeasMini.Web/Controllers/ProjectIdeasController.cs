using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ProjectIdeasMini.Data.Entities;
using ProjectIdeasMini.Data.Enums;
using ProjectIdeasMini.Data.Services;
using ProjectIdeasMini.Data.Services.Dtos;
using ProjectIdeasMini.Web.Models.ProjectIdeas;

namespace ProjectIdeasMini.Web.Controllers
{
    public class ProjectIdeasController : Controller
    {
        private readonly IProjectIdeaService _service;
        private readonly IMapper _mapper;

        public ProjectIdeasController(IProjectIdeaService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(string? search, ProjectCategory? category)
        {
            ViewData["Search"] = search;
            ViewData["Category"] = category;

            var ideas = await _service.GetAllAsync(search, category);
            return View(ideas);
        }

        public async Task<IActionResult> Details(int id)
        {
            var idea = await _service.GetByIdAsync(id);
            if (idea == null)
            {
                return NotFound();
            }
            return View(idea);
        }

        public IActionResult Create()
        {
            return View(new ProjectIdeaCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProjectIdeaCreateViewModel model)
        {
            // 1) Грешки от свързването и атрибутите за валидация.
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 2) Допълнителна проверка чрез сервиза (информация от базата).
            if (await _service.TitleExistsAsync(model.Title))
            {
                ModelState.AddModelError(string.Empty, "Идея с това заглавие вече съществува.");
                return View(model);
            }

            // 3) Преобразуване към DTO и запис чрез сервиза.
            var dto = _mapper.Map<ProjectIdeaCreateDto>(model);
            await _service.CreateAsync(dto);

            TempData["Message"] = "Идеята беше добавена успешно.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var idea = await _service.GetByIdAsync(id);
            if (idea == null)
            {
                return NotFound();
            }
            return View(idea);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProjectIdea idea)
        {
            if (id != idea.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(idea);
            }

            var existing = await _service.GetByIdAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Title = idea.Title;
            existing.Category = idea.Category;
            existing.Difficulty = idea.Difficulty;
            existing.EstimatedHours = idea.EstimatedHours;
            existing.Description = idea.Description ?? string.Empty;

            await _service.UpdateAsync(existing);
            TempData["Message"] = "Идеята беше редактирана успешно.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var idea = await _service.GetByIdAsync(id);
            if (idea == null)
            {
                return NotFound();
            }
            return View(idea);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            TempData["Message"] = "Идеята беше изтрита.";
            return RedirectToAction(nameof(Index));
        }
    }
}
