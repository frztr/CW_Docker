using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repositories.Migrations
{
    /// <inheritdoc />
    public partial class InitSql : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
-- 1) Справочники без внешних ключей
INSERT INTO role VALUES (1, 'admin');
INSERT INTO role VALUES (13, 'automechanic');
INSERT INTO role VALUES (12, 'driver');
INSERT INTO role VALUES (18, 'lawyer');
INSERT INTO role VALUES (19, 'lawyer1');

INSERT INTO document_type VALUES (1, 'СТС');
INSERT INTO document_type VALUES (2, 'ПТС');
INSERT INTO document_type VALUES (3, 'Страховой полис');

INSERT INTO fuel_type VALUES (1, 'Бензиновое топливо');
INSERT INTO fuel_type VALUES (2, 'Дизельное топливо');
INSERT INTO fuel_type VALUES (3, 'Газомоторное топливо');

INSERT INTO maintenance_type VALUES (1, 'Регулярное ТО (плановое)');
INSERT INTO maintenance_type VALUES (2, 'Сезонное ТО');
INSERT INTO maintenance_type VALUES (3, 'Внеплановое ТО');
INSERT INTO maintenance_type VALUES (4, 'Гарантийное ТО');
INSERT INTO maintenance_type VALUES (5, 'Предрейсовый контроль');
INSERT INTO maintenance_type VALUES (6, 'Послерейсовый контроль');

INSERT INTO manufacturer VALUES (1, 'Mercedes-Benz');
INSERT INTO manufacturer VALUES (2, 'Nissan');
INSERT INTO manufacturer VALUES (3, 'Ford');
INSERT INTO manufacturer VALUES (4, 'Hyundai');
INSERT INTO manufacturer VALUES (5, 'Renault');
INSERT INTO manufacturer VALUES (6, 'Peugeot');
INSERT INTO manufacturer VALUES (7, 'АвтоВАЗ');
INSERT INTO manufacturer VALUES (8, 'ГАЗ');
INSERT INTO manufacturer VALUES (9, 'УАЗ');
INSERT INTO manufacturer VALUES (10, 'Volkswagen');

INSERT INTO vehicle_category VALUES (1, 'Легковой автомобиль');
INSERT INTO vehicle_category VALUES (2, 'Грузовой автомобиль');
INSERT INTO vehicle_category VALUES (3, 'Автобус');
INSERT INTO vehicle_category VALUES (4, 'Трактор');

INSERT INTO vehicle_status VALUES (1, 'Эксплуатируется');
INSERT INTO vehicle_status VALUES (2, 'Законсервировано');
INSERT INTO vehicle_status VALUES (3, 'Списано');

-- 2) Таблицы, зависящие от справочников (FK: fuel_type, manufacturer, vehicle_category)
INSERT INTO oil_type VALUES (1, 'АИ-92', 1);
INSERT INTO oil_type VALUES (2, 'АИ-95', 1);
INSERT INTO oil_type VALUES (3, 'АИ-98', 1);
INSERT INTO oil_type VALUES (5, 'ДТ-Л', 2);
INSERT INTO oil_type VALUES (6, 'ДТ-З', 2);
INSERT INTO oil_type VALUES (7, 'ДТ-А', 2);
INSERT INTO oil_type VALUES (8, 'LPG', 3);
INSERT INTO oil_type VALUES (9, 'CNG', 3);
INSERT INTO oil_type VALUES (4, 'АИ-110+', 1);

INSERT INTO vehicle_model VALUES (1, 'Mercedes-Benz E-Class', 1, 1, 245, 1, 550);
INSERT INTO vehicle_model VALUES (3, 'Mercedes-Benz Sprinter City', 1, 3, 190, 2, 3500);
INSERT INTO vehicle_model VALUES (4, 'Nissan X-Trail', 2, 1, 150, 1, 500);
INSERT INTO vehicle_model VALUES (5, 'Nissan NT400', 2, 2, 150, 2, 3500);
INSERT INTO vehicle_model VALUES (6, 'Nissan Civilian', 2, 3, 135, 2, 3000);
INSERT INTO vehicle_model VALUES (7, 'Ford F-150', 3, 2, 400, 1, 1100);
INSERT INTO vehicle_model VALUES (8, 'Ford Transit', 3, 3, 170, 2, 3500);
INSERT INTO vehicle_model VALUES (9, 'Hyundai Tucson', 4, 1, 150, 1, 500);
INSERT INTO vehicle_model VALUES (10, 'Hyundai HD78', 4, 2, 170, 2, 4000);
INSERT INTO vehicle_model VALUES (11, 'Renault Duster', 5, 1, 115, 1, 450);
INSERT INTO vehicle_model VALUES (12, 'Renault Tractor', 5, 4, 120, 2, 6000);
INSERT INTO vehicle_model VALUES (13, 'Peugeot 508', 6, 1, 180, 1, 500);
INSERT INTO vehicle_model VALUES (14, 'Peugeot Boxer', 6, 2, 150, 2, 1500);
INSERT INTO vehicle_model VALUES (15, 'Lada Niva', 7, 1, 80, 1, 400);
INSERT INTO vehicle_model VALUES (16, 'ГАЗ Валдай', 8, 2, 135, 2, 5000);
INSERT INTO vehicle_model VALUES (17, 'ГАЗель City', 8, 3, 150, 3, 3500);
INSERT INTO vehicle_model VALUES (18, 'УАЗ Патриот', 9, 1, 140, 1, 800);
INSERT INTO vehicle_model VALUES (19, 'УАЗ Профи', 9, 2, 149, 2, 1200);
INSERT INTO vehicle_model VALUES (20, 'Volkswagen Golf', 10, 1, 130, 1, 500);
INSERT INTO vehicle_model VALUES (21, 'Volkswagen Traktor', 10, 4, 110, 2, 5000);
INSERT INTO vehicle_model VALUES (22, 'Volkswagen Crafter', 10, 3, 140, 2, 3500);
INSERT INTO vehicle_model VALUES (2, 'Mercedes-Benz Actros 4', 1, 2, 435, 2, 25000);

INSERT INTO spare_part VALUES (1, 'Масляный фильтр', 10);
INSERT INTO spare_part VALUES (2, 'Воздушный фильтр', 10);
INSERT INTO spare_part VALUES (3, 'Топливный фильтр', 10);
INSERT INTO spare_part VALUES (4, 'Салонный фильтр', 10);
INSERT INTO spare_part VALUES (5, 'Тормозные колодки', 5);
INSERT INTO spare_part VALUES (6, 'Тормозные диски', 5);
INSERT INTO spare_part VALUES (7, 'Тормозные барабаны', 3);
INSERT INTO spare_part VALUES (8, 'Тормозная жидкость', 20);
INSERT INTO spare_part VALUES (9, 'Амортизаторы', 10);
INSERT INTO spare_part VALUES (10, 'Стойки стабилизатора', 5);
INSERT INTO spare_part VALUES (11, 'Шаровые опоры', 10);
INSERT INTO spare_part VALUES (12, 'Рычаги подвески', 0);
INSERT INTO spare_part VALUES (13, 'Сайлентблоки', 10);
INSERT INTO spare_part VALUES (14, 'Рулевые наконечники', 0);
INSERT INTO spare_part VALUES (15, 'Рулевая рейка (ремонтный комплект)', 0);
INSERT INTO spare_part VALUES (16, 'Рулевая тяга', 0);
INSERT INTO spare_part VALUES (17, 'Аккумулятор (55 А·ч)', 3);
INSERT INTO spare_part VALUES (18, 'Аккумулятор (75 А·ч)', 7);
INSERT INTO spare_part VALUES (19, 'Лампы головного света (H4)', 50);
INSERT INTO spare_part VALUES (20, 'Лампы головного света (H7)', 50);
INSERT INTO spare_part VALUES (21, 'Лампы головного света (LED)', 20);
INSERT INTO spare_part VALUES (22, 'Реле', 7);
INSERT INTO spare_part VALUES (23, 'Термостат', 10);
INSERT INTO spare_part VALUES (24, 'Помпа', 4);
INSERT INTO spare_part VALUES (25, 'Радиатор охлаждения', 3);
INSERT INTO spare_part VALUES (26, 'Охлаждающая жидкость', 20);
INSERT INTO spare_part VALUES (27, 'Приводные валы (ШРУС)', 2);
INSERT INTO spare_part VALUES (28, 'Трансмиссионное масло', 20);
INSERT INTO spare_part VALUES (29, 'Сцепление (диск, корзина, выжимной подшипник)', 1);
INSERT INTO spare_part VALUES (30, 'Дворники', 4);
INSERT INTO spare_part VALUES (31, 'Брызговики', 10);
INSERT INTO spare_part VALUES (32, 'Замки дверей', 8);
INSERT INTO spare_part VALUES (33, 'Ремень ГРМ', 10);
INSERT INTO spare_part VALUES (34, 'Свечи зажигания', 50);

-- 3) Пользователи и роли (user -> role; automechanic, driver -> user)
INSERT INTO ""user"" (id, login, fio, password_hash, role_id) VALUES(1, 'admin', 'admin', '21232f297a57a5a743894a0e4a801fc3', 1);
INSERT INTO ""user"" (id, login, fio, password_hash, role_id) VALUES(4, 'shvarev.automechanic', 'Джон доу', 'AD4112B5D0C8D55B9F6F762B5CB15710', 13);
INSERT INTO ""user"" (id, login, fio, password_hash, role_id) VALUES(6, 'ivanov.driver', 'Иванов Иван Иванович', '4DFE6E220D16E7B633CFDD92BCC8050B', 12);

INSERT INTO automechanic VALUES (4, 'Автомеханик 3 разряда');

INSERT INTO driver VALUES (6, 1234567890, 6);

-- 4) Транспорт (vehicle -> vehicle_model, vehicle_status)
INSERT INTO vehicle VALUES (1, '1G1YY23P7N5100275', 'РО 210 37', 1, 2010, '2011-01-01 00:00:00+03', 1);
INSERT INTO vehicle VALUES (2, 'SAJHX1242WC820657', 'РО 211 37', 18, 2020, '2021-03-05 00:00:00+03', 1);
INSERT INTO vehicle VALUES (3, '1G1AT58HX97237532', 'Р 136 ХВ 725', 7, 2024, '2024-07-12 00:00:00+03', 1);
INSERT INTO vehicle VALUES (4, '1B4HR28Y5YF288697', 'С 954 СК 78', 2, 2015, '2015-03-14 00:00:00+03', 1);
INSERT INTO vehicle VALUES (5, '3VWCM21Y04M365098', 'О 820 ОУ 180', 3, 2017, '2017-11-01 00:00:00+03', 1);
INSERT INTO vehicle VALUES (6, '1G1PC5SB9E7216700', 'К 939 АТ 116', 5, 2018, '2018-06-10 00:00:00+03', 1);
INSERT INTO vehicle VALUES (7, '2G2WP522X41212467', 'У 736 ХВ 102', 10, 2012, '2014-08-12 00:00:00+04', 1);
INSERT INTO vehicle VALUES (8, '1FAHP2EW6CG184899', 'К 226 КА 36', 12, 2014, '2015-04-05 00:00:00+03', 2);
INSERT INTO vehicle VALUES (9, 'KMHCT4AEXDU348307', 'О 405 ЕА 74', 14, 2015, '2016-09-09 00:00:00+03', 2);
INSERT INTO vehicle VALUES (10, '3C63RRAL3EG281589', 'МС 858 67', 17, 2016, '2018-03-11 00:00:00+03', 1);
INSERT INTO vehicle VALUES (11, 'JTEBU5JR2D5117655', 'Н 341 ВН 80', 4, 2020, '2021-10-05 00:00:00+03', 1);
INSERT INTO vehicle VALUES (12, '1N4BA41E46C837757', 'Т 461 НС 82', 7, 2021, '2023-04-04 00:00:00+03', 1);
INSERT INTO vehicle VALUES (13, '2GNALPEK8D6368901', 'УР 125 156', 3, 2020, '2020-06-29 00:00:00+03', 1);
INSERT INTO vehicle VALUES (14, 'JA4LS31P6WP088194', '0264 МВ 43', 2, 2019, '2019-07-02 00:00:00+03', 1);
INSERT INTO vehicle VALUES (15, '1HGCM82704A054636', 'ЕМ 447 12', 19, 2018, '2019-01-04 00:00:00+03', 1);

-- 5) Таблицы, зависящие от vehicle
INSERT INTO fuel_measurement_history VALUES (6, 50, '2025-01-01 00:00:00+03', 2);
INSERT INTO fuel_measurement_history VALUES (7, 35, '2025-01-02 00:00:00+03', 2);
INSERT INTO fuel_measurement_history VALUES (8, 20, '2025-01-03 00:00:00+03', 2);
INSERT INTO fuel_measurement_history VALUES (9, 80, '2025-01-04 00:00:00+03', 2);
INSERT INTO fuel_measurement_history VALUES (10, 70, '2025-01-05 00:00:00+03', 2);
INSERT INTO fuel_measurement_history VALUES (11, 80, '2025-01-01 00:00:00+03', 3);
INSERT INTO fuel_measurement_history VALUES (12, 100, '2025-01-02 00:00:00+03', 3);
INSERT INTO fuel_measurement_history VALUES (13, 80, '2025-01-03 00:00:00+03', 3);
INSERT INTO fuel_measurement_history VALUES (14, 70, '2025-01-04 00:00:00+03', 3);
INSERT INTO fuel_measurement_history VALUES (15, 60, '2025-01-05 00:00:00+03', 3);
INSERT INTO fuel_measurement_history VALUES (16, 140, '2025-01-01 00:00:00+03', 4);
INSERT INTO fuel_measurement_history VALUES (17, 120, '2025-01-02 00:00:00+03', 4);
INSERT INTO fuel_measurement_history VALUES (18, 100, '2025-01-03 00:00:00+03', 4);
INSERT INTO fuel_measurement_history VALUES (19, 90, '2025-01-04 00:00:00+03', 4);
INSERT INTO fuel_measurement_history VALUES (20, 80, '2025-01-05 00:00:00+03', 4);
INSERT INTO fuel_measurement_history VALUES (21, 100, '2025-01-01 00:00:00+03', 5);
INSERT INTO fuel_measurement_history VALUES (22, 60, '2025-01-02 00:00:00+03', 5);
INSERT INTO fuel_measurement_history VALUES (23, 50, '2025-01-03 00:00:00+03', 5);
INSERT INTO fuel_measurement_history VALUES (24, 40, '2025-01-04 00:00:00+03', 5);
INSERT INTO fuel_measurement_history VALUES (25, 30, '2025-01-05 00:00:00+03', 5);
INSERT INTO fuel_measurement_history VALUES (27, 500, '-infinity', 11);
INSERT INTO fuel_measurement_history VALUES (28, 500, '2026-04-22 00:00:00+03', 11);
INSERT INTO fuel_measurement_history VALUES (26, 55.000, '-infinity', 6);
INSERT INTO fuel_measurement_history VALUES (4, 1110, '2025-01-30 00:00:00+03', 11);
INSERT INTO fuel_measurement_history VALUES (2, 498, '2025-01-02 00:00:00+03', 1);
INSERT INTO fuel_measurement_history VALUES (3, 35551112, '2025-01-03 00:00:00+03', 1);
INSERT INTO fuel_measurement_history VALUES (1, 1491, '2025-01-01 00:00:00+03', 1);
INSERT INTO fuel_measurement_history VALUES (30, 12, '2026-03-13 00:00:00+03', 12);
INSERT INTO fuel_measurement_history VALUES (31, 123, '2026-03-27 00:00:00+03', 4);
INSERT INTO fuel_measurement_history VALUES (32, 100, '2026-03-04 00:00:00+03', 11);
INSERT INTO fuel_measurement_history VALUES (29, 452, '2026-04-02 00:00:00+03', 1);
INSERT INTO fuel_measurement_history VALUES (33, 100, '2026-03-31 00:00:00+03', 5);
INSERT INTO fuel_measurement_history VALUES (34, 1000, '2026-03-11 00:00:00+03', 11);
INSERT INTO fuel_measurement_history VALUES (35, 258, '2026-03-12 00:00:00+03', 9);
INSERT INTO fuel_measurement_history VALUES (36, 100, '2026-03-13 00:00:00+03', 11);
INSERT INTO fuel_measurement_history VALUES (37, 100, '2026-03-04 00:00:00+03', 15);
INSERT INTO fuel_measurement_history VALUES (38, 500, '2026-03-27 00:00:00+03', 2);

INSERT INTO mileage_measurement_history VALUES (1, 100, '2025-01-01 00:00:00+03', 1);
INSERT INTO mileage_measurement_history VALUES (2, 120, '2025-01-02 00:00:00+03', 1);
INSERT INTO mileage_measurement_history VALUES (3, 130, '2025-01-03 00:00:00+03', 1);
INSERT INTO mileage_measurement_history VALUES (4, 150, '2025-01-04 00:00:00+03', 1);
INSERT INTO mileage_measurement_history VALUES (5, 200, '2025-01-05 00:00:00+03', 1);
INSERT INTO mileage_measurement_history VALUES (6, 60, '2025-01-01 00:00:00+03', 2);
INSERT INTO mileage_measurement_history VALUES (7, 150, '2025-01-02 00:00:00+03', 2);
INSERT INTO mileage_measurement_history VALUES (8, 200, '2025-01-03 00:00:00+03', 2);
INSERT INTO mileage_measurement_history VALUES (9, 280, '2025-01-04 00:00:00+03', 2);
INSERT INTO mileage_measurement_history VALUES (10, 300, '2025-01-05 00:00:00+03', 2);
INSERT INTO mileage_measurement_history VALUES (11, 50, '2025-01-01 00:00:00+03', 3);
INSERT INTO mileage_measurement_history VALUES (12, 130, '2025-01-02 00:00:00+03', 3);
INSERT INTO mileage_measurement_history VALUES (13, 160, '2025-01-03 00:00:00+03', 3);
INSERT INTO mileage_measurement_history VALUES (14, 230, '2025-01-04 00:00:00+03', 3);
INSERT INTO mileage_measurement_history VALUES (15, 250, '2025-01-05 00:00:00+03', 3);
INSERT INTO mileage_measurement_history VALUES (16, 40, '2025-01-01 00:00:00+03', 4);
INSERT INTO mileage_measurement_history VALUES (17, 120, '2025-01-02 00:00:00+03', 4);
INSERT INTO mileage_measurement_history VALUES (18, 130, '2025-01-03 00:00:00+03', 4);
INSERT INTO mileage_measurement_history VALUES (19, 170, '2025-01-04 00:00:00+03', 4);
INSERT INTO mileage_measurement_history VALUES (20, 180, '2025-01-05 00:00:00+03', 4);
INSERT INTO mileage_measurement_history VALUES (21, 140, '2025-01-01 00:00:00+03', 5);
INSERT INTO mileage_measurement_history VALUES (22, 200, '2025-01-02 00:00:00+03', 5);
INSERT INTO mileage_measurement_history VALUES (23, 300, '2025-01-03 00:00:00+03', 5);
INSERT INTO mileage_measurement_history VALUES (24, 395, '2025-01-04 00:00:00+03', 5);
INSERT INTO mileage_measurement_history VALUES (25, 405, '2025-01-05 00:00:00+03', 5);

INSERT INTO planned_maintenance_schedule VALUES (1, '2025-12-31 00:00:00+03', 1, 2);
INSERT INTO planned_maintenance_schedule VALUES (2, '2025-12-31 00:00:00+03', 1, 3);
INSERT INTO planned_maintenance_schedule VALUES (3, '2025-03-31 00:00:00+03', 2, 1);
INSERT INTO planned_maintenance_schedule VALUES (4, '2025-11-30 00:00:00+03', 2, 1);
INSERT INTO planned_maintenance_schedule VALUES (5, '2025-03-31 00:00:00+03', 2, 3);
INSERT INTO planned_maintenance_schedule VALUES (6, '2025-11-30 00:00:00+03', 2, 3);

INSERT INTO vehicle_document VALUES (1, 1, '1_STS.jpg', 1);
INSERT INTO vehicle_document VALUES (2, 2, '1_PTS.jpg', 1);
INSERT INTO vehicle_document VALUES (3, 3, '1_CASCO.jpg', 1);
INSERT INTO vehicle_document VALUES (5, 2, '2_PTS.jpg', 2);
INSERT INTO vehicle_document VALUES (6, 3, '2_CASCO.jpg', 2);
INSERT INTO vehicle_document VALUES (8, 2, '3_PTS.jpg', 3);
INSERT INTO vehicle_document VALUES (9, 3, '3_CASCO.jpg', 3);
INSERT INTO vehicle_document VALUES (7, 1, 'phjqnopi.fd5.jpg', 3);
INSERT INTO vehicle_document VALUES (10, 3, 'dep1etrq.zc0.svg', 5);
INSERT INTO vehicle_document VALUES (4, 3, 'fxicdqee.zax.svg', 5);
INSERT INTO vehicle_document VALUES (11, 3, 'esuolpxn.zz3.svg', 5);
INSERT INTO vehicle_document VALUES (12, 3, 'eqwisxxt.t40.svg', 5);
INSERT INTO vehicle_document VALUES (13, 3, 'blrwwnfg.22e.svg', 5);
INSERT INTO vehicle_document VALUES (14, 1, 'fs0skb40.mwm.svg', 4);
INSERT INTO vehicle_document VALUES (15, 2, 'wxx0q0ho.uzr.svg', 4);

INSERT INTO vehicle_photo VALUES (1, '1_1.jpg', 1);
INSERT INTO vehicle_photo VALUES (2, '1_2.jpg', 1);
INSERT INTO vehicle_photo VALUES (3, '1_3.jpg', 1);
INSERT INTO vehicle_photo VALUES (4, '2_1.jpg', 2);
INSERT INTO vehicle_photo VALUES (5, '2_2.jpg', 2);
INSERT INTO vehicle_photo VALUES (6, '3_1.jpg', 3);
INSERT INTO vehicle_photo VALUES (7, '3_2.jpg', 3);
INSERT INTO vehicle_photo VALUES (8, '3_3.jpg', 3);
INSERT INTO vehicle_photo VALUES (9, '4_1.jpg', 4);
INSERT INTO vehicle_photo VALUES (10, '5_1.jpg', 5);
INSERT INTO vehicle_photo VALUES (11, '6_1.jpg', 6);
INSERT INTO vehicle_photo VALUES (12, '7_1.jpg', 7);
INSERT INTO vehicle_photo VALUES (13, '8_1.jpg', 8);
INSERT INTO vehicle_photo VALUES (14, '9_1.jpg', 9);
INSERT INTO vehicle_photo VALUES (15, '10_1.jpg', 10);
INSERT INTO vehicle_photo VALUES (16, '11_1.jpg', 11);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
-- Обратный порядок: сначала дочерние таблицы, затем родительские (по FK)
DELETE FROM public.fuel_measurement_history WHERE id IN (
    1,2,3,4,5,
    6,7,8,9,10,
    11,12,13,14,15,
    16,17,18,19,20,
    21,22,23,24,25,
    26,27,28,29,30,
    31,32,33,34,35,
    36,37,38
);

DELETE FROM public.mileage_measurement_history WHERE id IN (1,2,3,4,5,6,7,8,9,10,
                                                            11,12,13,14,15,16,17,18,19,20,
                                                            21,22,23,24,25);

DELETE FROM public.vehicle_photo WHERE id IN (1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16);

DELETE FROM public.vehicle_document WHERE id IN (1,2,3,4,5,6,7,8,9,10,11,12,13,14,15);

DELETE FROM public.planned_maintenance_schedule WHERE id IN (1,2,3,4,5,6);

DELETE FROM public.vehicle WHERE id IN (1,2,3,4,5,6,7,8,9,10,11,12,13,14,15);

DELETE FROM public.automechanic WHERE user_id = 4;
DELETE FROM public.driver WHERE user_id = 6;
DELETE FROM public.""user"" WHERE id IN (1,4,6);

DELETE FROM public.spare_part WHERE id IN (
    1,2,3,4,5,6,7,8,9,10,
    11,12,13,14,15,16,17,18,19,20,
    21,22,23,24,25,26,27,28,29,30,
    31,32,33,34
);

DELETE FROM public.vehicle_model WHERE id IN (
    1,2,3,4,5,6,7,8,9,10,
    11,12,13,14,15,16,17,18,19,20,
    21,22
);

DELETE FROM public.vehicle_status WHERE id IN (1,2,3);

DELETE FROM public.manufacturer WHERE id IN (1,2,3,4,5,6,7,8,9,10);

DELETE FROM public.vehicle_category WHERE id IN (1,2,3,4);

DELETE FROM public.oil_type WHERE id IN (1,2,3,4,5,6,7,8,9);

DELETE FROM public.fuel_type WHERE id IN (1,2,3);

DELETE FROM public.maintenance_type WHERE id IN (1,2,3,4,5,6);

DELETE FROM public.document_type WHERE id IN (1,2,3);

DELETE FROM public.role WHERE id IN (1,12,13,18,19);
            ");
        }
    }
}
