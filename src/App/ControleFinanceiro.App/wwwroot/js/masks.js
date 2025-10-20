window.maskDate = {
    apply: function (element) {
        element.addEventListener('input', function (e) {
            let value = e.target.value.replace(/\D/g, '');

            if (value.length > 8)
                value = value.substring(0, 8);

            if (value.length > 4)
                value = value.replace(/^(\d{2})(\d{2})(\d{1,4})/, '$1/$2/$3');
            else if (value.length > 2)
                value = value.replace(/^(\d{2})(\d{1,2})/, '$1/$2');

            e.target.value = value;
        });
    }
};

window.maskCurrency = {
    apply: function (element) {
        element.addEventListener('input', function (e) {
            let value = e.target.value.replace(/\D/g, '');

            if (value.length < 3) {
                value = value.padStart(3, '0'); // Garante pelo menos "0,01"
            }

            let cents = value.slice(-2);
            let integer = value.slice(0, -2);

            integer = integer.replace(/^0+/, '') || '0'; // Remove zeros à esquerda

            let formatted = integer.replace(/\B(?=(\d{3})+(?!\d))/g, '.') + ',' + cents;

            e.target.value = formatted;
        });
    }
};