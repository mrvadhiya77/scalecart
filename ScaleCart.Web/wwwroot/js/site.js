(function () {
  function initPasswordFields() {
    document.querySelectorAll('.password-field').forEach(function (group) {
      var input = group.querySelector('input');
      var toggle = group.querySelector('.password-field__toggle');
      if (!input || !toggle || toggle.dataset.bound === 'true') {
        return;
      }

      toggle.dataset.bound = 'true';
      toggle.addEventListener('click', function () {
        var isHidden = input.type === 'password';
        input.type = isHidden ? 'text' : 'password';
        group.classList.toggle('password-field--visible', isHidden);
        toggle.setAttribute('aria-pressed', isHidden ? 'true' : 'false');
        toggle.setAttribute('aria-label', isHidden ? 'Hide password' : 'Show password');
      });
    });
  }

  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', initPasswordFields);
  } else {
    initPasswordFields();
  }
})();
