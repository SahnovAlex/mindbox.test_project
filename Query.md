Запрос:

    Таблицы:
        products
        categories

    Отношение многие ко многим. Промежуточная таблица: product_categories

    Связь таблиц:
        products.id => product_categories.product_id
        categories.id => product_categories.category_id

    Результат:
        select
            p.Name as [Имя продукта],
            c.Name as [Имя категории]
        from products p
        left join product_categories pc
            on p.id = pc.product_id
        left join categories c
            on c.id = pc.category_id;