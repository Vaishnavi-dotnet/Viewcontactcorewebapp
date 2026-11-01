
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewContact.Bussiness.Services;
using ViewContact.DataAccess.Entities;
using ViewContact.DataAccess.Repositories;
using ViewContact.Web.Models;

namespace ViewContact.Web.Controllers
{
    [Authorize]
    public class ContactsController : Controller
    {

        private readonly IContactService _contactService;
        private readonly IAppUserRepository _appUserRepository;
        private readonly ILogger<ContactsController> _logger;

        public ContactsController(
            IContactService contactService,
            IAppUserRepository appUserRepository,
            ILogger<ContactsController> logger)
        {
            _contactService = contactService;
            _appUserRepository = appUserRepository;
            _logger = logger;
        }



        public async Task<IActionResult> Index()
        {
            var viewModel = new ContactsViewModel();

            try
            {
                var contacts = await _contactService.GetAllAsync();

                if (IsAdmin())
                {
                    viewModel.Contacts = contacts;
                }
                else
                {
                    var userId = await GetCurrentAppUserIdAsync();

                    if (userId == null)
                        return Forbid();

                    viewModel.Contacts = contacts
                        .Where(c => c.AppUserId == userId)
                        .ToList();
                }

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while loading contacts.");

                TempData["ErrorMessage"] =
                    "Unable to load contacts. Please try again.";

                return RedirectToAction("Index", "Home");
            }
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContactsViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                await PopulateContactsAsync(viewModel);
                return View("Index", viewModel);
            }

            try
            {
                // Assign ownership to regular users.
                if (!IsAdmin())
                {
                    var userId = await GetCurrentAppUserIdAsync();

                    if (userId == null)
                        return Forbid();

                    viewModel.NewContact.AppUserId = userId;
                }
                else
                {
                    viewModel.NewContact.AppUserId = null;
                }

                await _contactService.AddAsync(viewModel.NewContact);

                TempData["SuccessMessage"] = "Contact saved successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating a contact.");

                TempData["ErrorMessage"] =
                    "Unable to save the contact. Please try again.";

                return RedirectToAction(nameof(Index));
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Contact contact)
        {
            if (id != contact.Id)
                return BadRequest();

            var existingContact = await _contactService.GetByIdAsync(id);

            if (existingContact == null)
                return NotFound();

            if (!IsAdmin())
            {
                var userId = await GetCurrentAppUserIdAsync();

                if (userId == null)
                    return Forbid();

                if (existingContact.AppUserId != userId)
                    return Forbid();
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] =
                    "Please enter valid contact details.";
                return RedirectToAction(nameof(Index));
            }


            try
            {
                existingContact.Name = contact.Name;
                existingContact.Phone = contact.Phone;
                existingContact.Email = contact.Email;

                await _contactService.UpdateAsync(existingContact);

                TempData["SuccessMessage"] = "Contact updated successfully!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating contact {ContactId}.", id);

                TempData["ErrorMessage"] =
                    "Unable to update the contact. Please try again.";
            }

            return RedirectToAction(nameof(Index));

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var contact = await _contactService.GetByIdAsync(id);

            if (contact == null)
                return NotFound();

            if (!IsAdmin())
            {
                var userId = await GetCurrentAppUserIdAsync();

                if (userId == null)
                    return Forbid();

                if (contact.AppUserId != userId)
                    return Forbid();
            }

            try
            {
                await _contactService.DeleteAsync(id);

                TempData["SuccessMessage"] = "Contact deleted successfully!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting contact {ContactId}.", id);

                TempData["ErrorMessage"] =
                    "Unable to delete the contact. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }


        private async Task<int?> GetCurrentAppUserIdAsync()
        {
            var username = User.Identity?.Name;

            if (string.IsNullOrWhiteSpace(username))
                return null;

            var user = await _appUserRepository.GetByUsernameAsync(username);

            return user?.Id;
        }

        private bool IsAdmin()
        {
            return User.IsInRole("Admin");
        }
        //helper method
        private async Task PopulateContactsAsync(ContactsViewModel viewModel)
        {
            var contacts = await _contactService.GetAllAsync();

            if (IsAdmin())
            {
                viewModel.Contacts = contacts;
                return;
            }

            var userId = await GetCurrentAppUserIdAsync();

            viewModel.Contacts = userId == null
                ? new List<Contact>()
                : contacts.Where(c => c.AppUserId == userId).ToList();
        }
    }
}
