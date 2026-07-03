function toggleSection(controlId, targetId, expectedValue) {
    var control = document.getElementById(controlId);
    var target = document.getElementById(targetId);
    if (!control || !target) return;
    var value = control.value || (control.querySelector('input:checked') && control.querySelector('input:checked').value);
    target.style.display = value === expectedValue ? 'block' : 'none';
}
