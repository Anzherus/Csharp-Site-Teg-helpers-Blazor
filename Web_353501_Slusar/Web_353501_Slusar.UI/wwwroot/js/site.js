// AJAX загрузка страниц пагинации
$(document).ready(function() {
    // Подписываемся на клик по кнопкам пейджера
    $(document).on('click', '.pagination .page-link', function(e) {
        e.preventDefault(); // Отменяем переход по ссылке
        
        var url = $(this).attr('href'); // Получаем URL страницы
        
        if (!url || url === '#') {
            return; // Если ссылка пустая, ничего не делаем
        }
        
        // Добавляем заголовок для AJAX запроса
        $.ajaxSetup({
            beforeSend: function(xhr) {
                xhr.setRequestHeader('X-Requested-With', 'XMLHttpRequest');
            }
        });
        
        // Показываем индикатор загрузки (опционально)
        var $productList = $('#product-list');
        $productList.fadeOut(200, function() {
            // Загружаем только часть страницы через AJAX
            $productList.load(url + ' #product-list > *', function(response, status, xhr) {
                if (status === "error") {
                    console.error("Ошибка загрузки: " + xhr.status + " " + xhr.statusText);
                    $productList.html('<div class="alert alert-danger">Ошибка загрузки данных. Пожалуйста, обновите страницу.</div>');
                }
                $productList.fadeIn(200);
                
                // Обновляем URL в браузере без перезагрузки страницы
                if (window.history && window.history.pushState) {
                    window.history.pushState({path: url}, '', url);
                }
            });
        });
    });
    
    // Обработка кнопок "Назад" и "Вперёд" браузера
    window.addEventListener('popstate', function(e) {
        if (e.state && e.state.path) {
            location.href = e.state.path;
        }
    });
});

