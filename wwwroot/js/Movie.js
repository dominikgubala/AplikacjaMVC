document.addEventListener('DOMContentLoaded', () => {
    const buttons = document.querySelectorAll('a[data-action="deleteMovie"]');
    buttons.forEach((btn) => {
        btn.addEventListener('click', (ev) => {
        const response = confirm("Czy na pewno chcesz usunąć ten film?");
        if (!response) {
            ev.preventDefault();
        }
    });
    });


    const response = document.getElementById('data-response');
    if (response && response.hasAttribute('data-type')) {
        const title = response.getAttribute('data-name') ?? '';
        switch (response.getAttribute('data-type')) {
            case 'Add':
                alert(`Film ${title} został dodany`);
                break;
            case 'Edit':
                alert(`Film ${title} został edytowany`);
                break;
            case 'Delete':
                alert(`Film ${title} został usunięty`);
                break;
        }
    }
});