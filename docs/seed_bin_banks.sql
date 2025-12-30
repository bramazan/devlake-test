-- =====================================================
-- BIN CODES AND BANKS SEED DATA
-- Generated from Yurtiçi_BIN_Tablo.xlsx on 2025-12-28 00:02:53
-- Total Banks: 62
-- Total BIN Entries: 1135
-- =====================================================

BEGIN;

-- =====================================================
-- BANKS TABLE (UPSERT)
-- =====================================================

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0010', 'T.C.ZİRAAT BANKASI A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0012', 'T.HALK BANKASI A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0015', 'T. VAKIFLAR BANKASI T.A.O.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0046', 'AKBANK T.A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0059', 'ŞEKERBANK T.A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0062', 'T. GARANTİ BANKASI A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0064', 'T. İŞ BANKASI A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0067', 'YAPI VE KREDİ BANKASI A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0091', 'ARAP TÜRK BANKASI AŞ.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0092', 'CITIBANK A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0096', 'TURKISH BANK A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0099', 'ING BANK A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0103', 'FIBABANKA A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0108', 'TURKLAND BANK A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0109', 'ICBC TURKEY BANK A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0111', 'FİNANS BANK A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0123', 'HSBC BANK A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0124', 'ALTERNATİF BANK A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0125', 'BURGAN BANK A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0134', 'DENİZBANK A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0135', 'ANADOLUBANK A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0143', 'AKTİF YATIRIM BANKASI A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0146', 'ODEA BANK A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0150', 'Golden Global Yatırım Bankası A.Ş', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0157', 'Enpara Bank A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0209', 'ZİRAAT KATILIM BANKASI A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0210', 'VAKIF KATILIM BANKASI A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0211', 'Türkiye Emlak Katılım Bankası A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0212', 'Hayat Finans Katılım Bankası A.Ş', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0213', 'T.O.M KATILIM BANKASI', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0214', 'Dünya Katılım Bankası A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0825', 'BİRLEŞİK ÖDEME', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0828', 'Belbim Elektronik Para AŞ', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0833', 'Payporter Ödeme Hizmetleri ve Elektronik Para A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0835', 'VODAFONE ELEKTRONİK PARA VE ÖDEME HİZMETLERİ A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0838', 'SİPAY', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0839', 'OZAN ODEME', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0842', 'Moneypay Ödeme ve Elektronik Para Hizmetleri A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0845', 'Vepara Elektronik Para ve Ödeme Hizmetleri A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0846', 'Parolapara Elektronik Para ve Ödeme Hizmetleri A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0849', 'Payco Elektronik Para ve Ödeme Hizmetleri A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0850', 'BPN Ödeme & E-Para Hizmetleri A.Ş. ', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0854', 'Vizyon Elektronik Para ve Ödeme Hizmetleri A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0864', 'IYZI ODEME VE ELEKTRONIK PARA HIZMETLERI A.Ş', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0870', 'TT Ödeme ve Elektronik Para Hizmetleri A.Ş. ', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0890', 'FUPS', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0893', 'Dgpara Ödeme ve Elektronik Para Kuruluşu A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0894', 'Ahlatcı Ödeme ve Elektronik Para Hizmetleri A.Ş', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0900', 'DENİZBANK A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0911', 'AS Ödeme Hizmetleri ve Elektronik Para A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0912', 'Tom Pay Elektronik Para ve Ödeme Hizmetleri A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '0914', 'Papel Elektronik Para ve Ödeme Hizmetleri A.Ş. ', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '6002', 'PAPARA ELEKTRONİK PARA HİZMETLERİ A.Ş', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '6003', 'POSTA VE TELGRAF TEŞKİLATI A.Ş.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '6004', 'İNİNAL ÖDEME VE ELEKTRONİK PARA HİZMETLERİ AŞ.', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '6005', 'TURKCELL ELEKTRONİK PARA VE ÖDEME HİZMETLERİ', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

INSERT INTO banks (id, code, name, is_active, created_at, updated_at)
VALUES (gen_random_uuid(), '6006', 'PALADYUM ELEKTRONİK PARAVE ÖDEME HİZMETLERİ', true, NOW(), NOW())
ON CONFLICT (code) DO UPDATE SET name = EXCLUDED.name, updated_at = NOW();

-- =====================================================
-- BIN CODES TABLE (REPLACE ALL)
-- =====================================================

-- Delete existing BIN codes
DELETE FROM bin_codes;

-- Insert new BIN codes
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40459100, 40459199, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40781400, 40781499, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41322600, 41322699, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43452800, 43452899, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43452900, 43452999, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43956100, 43956199, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44467600, 44467699, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44467700, 44467799, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44467800, 44467899, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44750400, 44750499, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45467100, 45467199, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45467200, 45467299, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45467300, 45467399, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46095200, 46095299, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46988400, 46988499, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47661900, 47661999, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48246500, 48246599, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48714600, 48714699, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48714700, 48714799, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48714800, 48714899, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48714900, 48714999, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51188500, 51188599, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51244000, 51244099, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51366200, 51366299, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51693200, 51693299, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52352900, 52352999, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52532900, 52532999, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52768200, 52768299, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52773700, 52773799, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52820800, 52820899, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53069957, 53069957, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53361233, 53361233, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53376442, 53376442, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53376444, 53376444, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53376465, 53376465, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53647926, 53647926, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45683800, 45683800, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49410100, 49410100, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53647951, 53647951, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53090500, 53090599, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53110200, 53110299, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53315400, 53315499, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53318413, 53318413, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53376451, 53376451, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53647928, 53647928, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53318464, 53318464, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53498100, 53498199, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53573500, 53573599, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53747000, 53747099, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54237400, 54237499, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54294100, 54294199, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54695700, 54695799, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54728700, 54728799, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54944900, 54944999, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65008300, 65008399, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65026800, 65026899, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65027300, 65027399, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65027400, 65027499, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65084600, 65084699, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65084800, 65085099, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65084700, 65084799, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67612300, 67612399, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67612400, 67612499, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65876700, 65876799, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65876800, 65876899, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97921700, 97921799, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97928000, 97928099, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97928600, 97928699, '0010', 'T.C.ZİRAAT BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40104900, 40104999, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41551400, 41551499, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41551500, 41551599, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41660700, 41660799, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42103000, 42103099, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42348000, 42348099, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44750500, 44750599, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45145400, 45145499, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45694400, 45694499, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46626000, 46626099, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47855100, 47855199, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49209400, 49209499, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49209500, 49209599, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49885200, 49885299, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49982100, 49982199, '0012', 'T.HALK BANKASI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51005600, 51005699, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52137800, 52137899, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52628900, 52628999, '0012', 'T.HALK BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52629000, 52629099, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52728400, 52728499, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53524100, 53524199, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53650300, 53650399, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53750000, 53750099, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54043500, 54043599, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54308100, 54308199, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55287900, 55287999, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 63900100, 63900199, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67625800, 67625899, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97921000, 97921011, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97921200, 97921299, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923895, 97923895, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923810, 97923810, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923820, 97923820, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923820, 97923820, '0012', 'T.HALK BANKASI A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923830, 97923830, '0012', 'T.HALK BANKASI A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97928203, 97928205, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 9001203, 9001203, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54269400, 54269400, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97924400, 97924499, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97928200, 97928202, '0012', 'T.HALK BANKASI A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923880, 97923880, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923890, 97923890, '0012', 'T.HALK BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 11301500, 11301500, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40294000, 40294099, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40908400, 40908499, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41172400, 41172499, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41194300, 41194399, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41194400, 41194499, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41197900, 41197999, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41579200, 41579299, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42347800, 42347899, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42894500, 42894599, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43453000, 43453099, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'debit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43472400, 43472499, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44267100, 44267199, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45925200, 45925299, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47990900, 47990999, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48361200, 48361299, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49100500, 49100599, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49384100, 49384199, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49384600, 49384699, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52001700, 52001799, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52244100, 52244199, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52759008, 52759008, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53136900, 53136999, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53557600, 53557699, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53577500, 53577599, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53750400, 53750499, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54004500, 54004599, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54004600, 54004699, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54211900, 54211999, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54279800, 54279899, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54280400, 54280499, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54724400, 54724499, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55210100, 55210199, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55454800, 55454899, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55546700, 55546799, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 58931100, 58931199, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65005200, 65005299, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65017000, 65017099, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65877801, 65877803, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920900, 97920999, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97925600, 97925699, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97928300, 97928300, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97928301, 97928301, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97926901, 97926901, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65092300, 65092399, '0015', 'T. VAKIFLAR BANKASI T.A.O.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 11303200, 11303200, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 11503200, 11503200, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40214200, 40214299, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'debit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40245800, 40245899, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40245900, 40245999, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40431500, 40431599, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40435000, 40435000, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40601500, 40601599, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41352800, 41352899, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41635000, 41635099, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41656300, 41656399, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42730800, 42730899, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42770700, 42770799, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43984500, 43984599, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44024700, 44024799, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44027300, 44027399, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44027400, 44027499, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44029300, 44029399, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44029400, 44029400, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'debit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44029408, 44029409, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'debit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44029500, 44029599, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44750300, 44750399, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45091800, 45091899, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45564500, 45564599, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45902600, 45902699, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46918800, 46918899, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47410800, 47410800, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47922700, 47922799, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48949400, 48949499, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48949500, 48949599, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48949600, 48949699, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49702200, 49702299, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51013800, 51013899, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51013900, 51013999, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51022100, 51022199, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51280300, 51280399, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51978000, 51978099, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52434600, 52434699, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52483900, 52483999, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52484000, 52484099, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52531400, 52531499, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52892000, 52892099, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52892600, 52892699, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53085300, 53085399, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53153100, 53153199, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53453800, 53453899, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53521700, 53521700, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53521708, 53521708, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53753700, 53753799, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54512400, 54512499, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54514800, 54514899, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54798500, 54798599, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54999800, 54999899, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55044900, 55044999, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55220700, 55220799, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55309000, 55309099, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 60632900, 60632999, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67640600, 67640699, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67657800, 67657899, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65085800, 65085804, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65085900, 65085901, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65086100, 65086105, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65086000, 65086000, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927600, 97927699, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97922300, 97922300, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97926400, 97926400, '0032', 'TÜRK EKONOMİ BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41325200, 41325299, '0046', 'AKBANK T.A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42566900, 42566999, '0046', 'AKBANK T.A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43207100, 43207199, '0046', 'AKBANK T.A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43207200, 43207299, '0046', 'AKBANK T.A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43550800, 43550899, '0046', 'AKBANK T.A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43550900, 43550999, '0046', 'AKBANK T.A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47485300, 47485399, '0046', 'AKBANK T.A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47485400, 47485499, '0046', 'AKBANK T.A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47968000, 47968099, '0046', 'AKBANK T.A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47968100, 47968199, '0046', 'AKBANK T.A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51275400, 51275499, '0046', 'AKBANK T.A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51664300, 51664399, '0046', 'AKBANK T.A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51684000, 51684099, '0046', 'AKBANK T.A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51684100, 51684199, '0046', 'AKBANK T.A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52093200, 52093299, '0046', 'AKBANK T.A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52180700, 52180799, '0046', 'AKBANK T.A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52194200, 52194299, '0046', 'AKBANK T.A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52434700, 52434799, '0046', 'AKBANK T.A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53425300, 53425399, '0046', 'AKBANK T.A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53528000, 53528099, '0046', 'AKBANK T.A.Ş.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53544900, 53544999, '0046', 'AKBANK T.A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54504637, 54504637, '0046', 'AKBANK T.A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54504690, 54504690, '0046', 'AKBANK T.A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55260800, 55260899, '0046', 'AKBANK T.A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55260900, 55260999, '0046', 'AKBANK T.A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55305600, 55305699, '0046', 'AKBANK T.A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55711300, 55711399, '0046', 'AKBANK T.A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55782900, 55782999, '0046', 'AKBANK T.A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 58900400, 58900499, '0046', 'AKBANK T.A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920600, 97920600, '0046', 'AKBANK T.A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920610, 97920610, '0046', 'AKBANK T.A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920620, 97920621, '0046', 'AKBANK T.A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920622, 97920625, '0046', 'AKBANK T.A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920700, 97920700, '0046', 'AKBANK T.A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920705, 97920705, '0046', 'AKBANK T.A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920710, 97920710, '0046', 'AKBANK T.A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920715, 97920715, '0046', 'AKBANK T.A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920720, 97920727, '0046', 'AKBANK T.A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920800, 97920800, '0046', 'AKBANK T.A.Ş.', 'debit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920820, 97920820, '0046', 'AKBANK T.A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920840, 97920842, '0046', 'AKBANK T.A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920860, 97920861, '0046', 'AKBANK T.A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40383600, 40383699, '0059', 'ŞEKERBANK T.A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41115600, 41115699, '0059', 'ŞEKERBANK T.A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41115700, 41115799, '0059', 'ŞEKERBANK T.A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41115800, 41115899, '0059', 'ŞEKERBANK T.A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41115900, 41115999, '0059', 'ŞEKERBANK T.A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42108600, 42108699, '0059', 'ŞEKERBANK T.A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42383300, 42383399, '0059', 'ŞEKERBANK T.A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45906800, 45906899, '0059', 'ŞEKERBANK T.A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45637200, 45637200, '0059', 'ŞEKERBANK T.A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48940100, 48940199, '0059', 'ŞEKERBANK T.A.Ş.', 'debit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49383700, 49383700, '0059', 'ŞEKERBANK T.A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49406400, 49406499, '0059', 'ŞEKERBANK T.A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45637200, 45637200, '0059', 'ŞEKERBANK T.A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49431600, 49431600, '0059', 'ŞEKERBANK T.A.Ş.', 'debit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51684600, 51684699, '0059', 'ŞEKERBANK T.A.Ş.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51975300, 51975399, '0059', 'ŞEKERBANK T.A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52139400, 52139499, '0059', 'ŞEKERBANK T.A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52540400, 52540499, '0059', 'ŞEKERBANK T.A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53086600, 53086699, '0059', 'ŞEKERBANK T.A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54731100, 54731199, '0059', 'ŞEKERBANK T.A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54920800, 54920899, '0059', 'ŞEKERBANK T.A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 58971300, 58971399, '0059', 'ŞEKERBANK T.A.Ş.', 'debit', 'proprietary', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65017500, 65017599, '0059', 'ŞEKERBANK T.A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65877100, 65877101, '0059', 'ŞEKERBANK T.A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67683200, 67683299, '0059', 'ŞEKERBANK T.A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97921100, 97921199, '0059', 'ŞEKERBANK T.A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97926801, 97926801, '0059', 'ŞEKERBANK T.A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 34000000, 34999999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37000000, 37442099, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37442100, 37442199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37442200, 37442299, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37442300, 37442399, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37442400, 37442499, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37442500, 37442599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37442600, 37442699, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37442700, 37442799, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37442800, 37442899, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37442900, 37562199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37562200, 37562299, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37562300, 37562399, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37562400, 37562499, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37562500, 37562599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37562600, 37562699, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37562700, 37562799, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37562800, 37562899, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37562900, 37562999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37563000, 37563099, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37563100, 37563199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37563200, 37713699, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37713700, 37713799, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37713800, 37759599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37759600, 37759699, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37759700, 37759799, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37759800, 37759899, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37759900, 37759999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 37760000, 37999999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'amex', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40173800, 40173899, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40328000, 40328099, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40366600, 40366699, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40430800, 40430899, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40505100, 40505199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40509000, 40509099, '0062', 'T. GARANTİ BANKASI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40666500, 40666599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40666600, 40666699, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40921900, 40921999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41014100, 41014199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41383600, 41383699, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42055700, 42055799, '0062', 'T. GARANTİ BANKASI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42688600, 42688699, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42688700, 42688799, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42688800, 42688899, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42688900, 42688999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42731400, 42731499, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42731500, 42731599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42822000, 42822099, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42822100, 42822199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43215400, 43215499, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43295100, 43295199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43295200, 43295299, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43295300, 43295399, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43295400, 43295499, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44847200, 44847299, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46227400, 46227499, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46729300, 46729399, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46729400, 46729499, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46729500, 46729599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47415100, 47415199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47421500, 47421599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47966000, 47966099, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47966100, 47966199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47966200, 47966299, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47968200, 47968299, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48248900, 48248999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48249000, 48249099, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48249100, 48249199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48707400, 48707499, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48707500, 48707599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48945500, 48945599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48947800, 48947899, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49017500, 49017599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49218600, 49218699, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49218700, 49218799, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49219300, 49219399, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49384500, 49384599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51491500, 51491599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51694300, 51694399, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51696100, 51696199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51704000, 51704099, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51704100, 51704199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51704200, 51704299, '0062', 'T. GARANTİ BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51704800, 51704899, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51704900, 51704999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52006800, 52006800, '0062', 'T. GARANTİ BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52009700, 52009799, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52092200, 52092299, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52094000, 52094099, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52098800, 52098899, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52182400, 52182499, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52182500, 52182599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52220400, 52220499, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52465900, 52465999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52695500, 52695599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52893900, 52893999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52895600, 52895699, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53316900, 53316999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53426100, 53426199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53542900, 53542999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53548800, 53548899, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53782900, 53782999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53812100, 53812199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53812400, 53812499, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53813900, 53813999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53819600, 53819699, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54003600, 54003699, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54003700, 54003799, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54011800, 54011899, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54066900, 54066999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54070900, 54070999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54186500, 54186599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54203000, 54203099, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54373800, 54373899, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54407800, 54407899, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54893500, 54893599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54999700, 54999799, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55313000, 55313099, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55425300, 55425399, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55425400, 55425499, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55496000, 55496099, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55702300, 55702399, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55869900, 55869999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 58931800, 58931899, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 60138200, 60191199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 60191300, 60300499, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 60300600, 60307199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 60307300, 60312499, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 60312600, 60332199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 60332300, 60334299, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 60334400, 60364899, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 60365000, 60370899, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 62000300, 62240299, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 62240300, 62240399, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 62240400, 62716099, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 62716200, 62746199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 62746300, 62750999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 62751100, 62776799, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 62776900, 62944099, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 63888800, 63888899, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67060600, 67060699, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67625500, 67625599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67628300, 67628399, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67665100, 67665199, '0062', 'T. GARANTİ BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67682700, 67682799, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 68580000, 68580099, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 69075000, 69075999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 90010500, 91119999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 94000100, 94007499, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 95510000, 95599999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 96666600, 97919999, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920500, 97920599, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923600, 97923612, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923614, 97923652, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923654, 97923666, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923668, 97923686, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923688, 97923699, '0062', 'T. GARANTİ BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97922900, 97922903, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97922903, 97922907, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97930000, 99880299, '0062', 'T. GARANTİ BANKASI A.Ş.', 'credit', 'union_pay', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40399800, 40399899, '0064', 'T. İŞ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41834200, 41834299, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41834300, 41834399, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41834400, 41834499, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41834500, 41834599, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42055600, 42055699, '0064', 'T. İŞ BANKASI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43833100, 43833199, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44107500, 44107599, '0064', 'T. İŞ BANKASI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44107600, 44107699, '0064', 'T. İŞ BANKASI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44107700, 44107799, '0064', 'T. İŞ BANKASI A.Ş.', 'debit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45080300, 45080399, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45431400, 45431499, '0064', 'T. İŞ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45431800, 45431899, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45435800, 45435899, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45435900, 45435999, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45436000, 45436099, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46092500, 46092599, '0064', 'T. İŞ BANKASI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47395600, 47395699, '0064', 'T. İŞ BANKASI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47395700, 47395799, '0064', 'T. İŞ BANKASI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47399800, 47399899, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47430100, 47430199, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47434000, 47434099, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47450800, 47450899, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47961000, 47961099, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47430810, 47430811, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48360200, 48360299, '0064', 'T. İŞ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48937500, 48937599, '0064', 'T. İŞ BANKASI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51015200, 51015299, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52538200, 52538299, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53380300, 53380399, '0064', 'T. İŞ BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53465300, 53465399, '0064', 'T. İŞ BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53527900, 53527999, '0064', 'T. İŞ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53551400, 53551499, '0064', 'T. İŞ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53747500, 53747599, '0064', 'T. İŞ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53754800, 53754899, '0064', 'T. İŞ BANKASI A.Ş.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53756700, 53756799, '0064', 'T. İŞ BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54066700, 54066799, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54066800, 54066899, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54144000, 54144099, '0064', 'T. İŞ BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54377100, 54377199, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54525400, 54525499, '0064', 'T. İŞ BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54823700, 54823799, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55209600, 55209699, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55242700, 55242799, '0064', 'T. İŞ BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55305800, 55305899, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55928900, 55928999, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 58928300, 58928399, '0064', 'T. İŞ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65008200, 65008299, '0064', 'T. İŞ BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65009200, 65009299, '0064', 'T. İŞ BANKASI A.Ş.', 'debit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65017300, 65017399, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65045600, 65045699, '0064', 'T. İŞ BANKASI A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65098700, 65098799, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65099000, 65099099, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920410, 97920411, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920470, 97920479, '0064', 'T. İŞ BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923300, 97923399, '0064', 'T. İŞ BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40162200, 40162299, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40480900, 40480999, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40628100, 40628199, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41338200, 41338299, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41439200, 41439299, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42034200, 42034299, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42034300, 42034399, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43483900, 43483999, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44210600, 44210699, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44621200, 44621299, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45063400, 45063499, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45535900, 45535999, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47961200, 47961299, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47962000, 47962099, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47979400, 47979499, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47979500, 47979599, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49098300, 49098399, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49120500, 49120599, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49120600, 49120699, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49212800, 49212899, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49213000, 49213099, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49213100, 49213199, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49431400, 49431499, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52303400, 52303499, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52462700, 52462799, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52586400, 52586499, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53391300, 53391399, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53543500, 53543599, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53560100, 53560199, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53560200, 53560299, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53751800, 53751899, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53783300, 53783399, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54006100, 54006199, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54006200, 54006299, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54006300, 54006399, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54012200, 54012299, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54012900, 54012999, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54211700, 54211799, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54510300, 54510399, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54962400, 54962499, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55264500, 55264599, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55265900, 55265999, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 60379700, 60379799, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 63900400, 63900499, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65016100, 65016199, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65083700, 65083704, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65083706, 65083706, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65083708, 65083709, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65876000, 65876002, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65736600, 65736699, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65799800, 65799899, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67616600, 67616699, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97921500, 97921501, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97924100, 97924199, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97926300, 97926399, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 2006700, 2006799, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'proprietary', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 1006700, 1006799, '0067', 'YAPI VE KREDİ BANKASI A.Ş.', 'credit', 'proprietary', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43789700, 43789799, '0092', 'CITIBANK A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47150900, 47150999, '0092', 'CITIBANK A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55349300, 55349399, '0092', 'CITIBANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55508700, 55508799, '0092', 'CITIBANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 9009601, 9009601, '0096', 'TURKISH BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51859900, 51859999, '0096', 'TURKISH BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52993900, 52993999, '0096', 'TURKISH BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55209800, 55209899, '0096', 'TURKISH BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55803000, 55803099, '0096', 'TURKISH BANK A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 58928800, 58928899, '0096', 'TURKISH BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67752200, 67752299, '0096', 'TURKISH BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54057200, 54057299, '0096', 'TURKISH BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40068412, 40068412, '0099', 'ING BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40857900, 40857900, '0099', 'ING BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40857925, 40857925, '0099', 'ING BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40858100, 40858100, '0099', 'ING BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41407000, 41407099, '0099', 'ING BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42032200, 42032200, '0099', 'ING BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42032255, 42032255, '0099', 'ING BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42032300, 42032300, '0099', 'ING BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42032348, 42032348, '0099', 'ING BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42032400, 42032400, '0099', 'ING BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42032448, 42032448, '0099', 'ING BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42309142, 42309142, '0099', 'ING BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45557100, 45557199, '0099', 'ING BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47963200, 47963200, '0099', 'ING BANK A.Ş.', 'debit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47963300, 47963399, '0099', 'ING BANK A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48029631, 48029631, '0099', 'ING BANK A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49080500, 49080599, '0099', 'ING BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49080600, 49080699, '0099', 'ING BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49080700, 49080799, '0099', 'ING BANK A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49080820, 49080820, '0099', 'ING BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51015100, 51015199, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51414000, 51414099, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51794600, 51794699, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52697300, 52697399, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52697500, 52697599, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53140100, 53140199, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53244300, 53244399, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53513700, 53513799, '0099', 'ING BANK A.Ş.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53527000, 53527099, '0099', 'ING BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54002400, 54002499, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54002500, 54002599, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54202900, 54202999, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54260500, 54260599, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54296500, 54296599, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54296700, 54296799, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54776500, 54776599, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54881900, 54881999, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55007400, 55007499, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55047800, 55047899, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55429700, 55429799, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55457000, 55457099, '0099', 'ING BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 60332200, 60332299, '0099', 'ING BANK A.Ş.', 'debit', 'proprietary', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67636600, 67636699, '0099', 'ING BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67640200, 67640299, '0099', 'ING BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97924200, 97924201, '0099', 'ING BANK A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97921400, 97921401, '0099', 'ING BANK A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97922400, 97922406, '0099', 'ING BANK A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97922413, 97922414, '0099', 'ING BANK A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927500, 97927500, '0099', 'ING BANK A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97924210, 97924210, '0099', 'ING BANK A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52714900, 52714999, '0103', 'FIBABANKA A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54362400, 54362499, '0103', 'FIBABANKA A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55737400, 55737499, '0103', 'FIBABANKA A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 60334300, 60334399, '0103', 'FIBABANKA A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67121700, 67121799, '0103', 'FIBABANKA A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53788900, 53788999, '0103', 'FIBABANKA A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53620200, 53620299, '0103', 'FIBABANKA A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52953400, 52953499, '0103', 'FIBABANKA A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52732500, 52732599, '0103', 'FIBABANKA A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52702200, 52702299, '0103', 'FIBABANKA A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52696300, 52696399, '0103', 'FIBABANKA A.Ş.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52560452, 52560452, '0103', 'FIBABANKA A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52202179, 52202179, '0103', 'FIBABANKA A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52094794, 52094794, '0103', 'FIBABANKA A.Ş.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52074559, 52074559, '0103', 'FIBABANKA A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52074539, 52074539, '0103', 'FIBABANKA A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53145793, 53145793, '0108', 'TURKLAND BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 60300500, 60300599, '0108', 'TURKLAND BANK A.Ş.', 'debit', 'proprietary', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67642900, 67642999, '0108', 'TURKLAND BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41372900, 41372999, '0109', 'ICBC TURKEY BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41397200, 41397299, '0109', 'ICBC TURKEY BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44598800, 44598899, '0109', 'ICBC TURKEY BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45605700, 45605799, '0109', 'ICBC TURKEY BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45605900, 45605999, '0109', 'ICBC TURKEY BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51402500, 51402599, '0109', 'ICBC TURKEY BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52187500, 52187599, '0109', 'ICBC TURKEY BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52708000, 52708099, '0109', 'ICBC TURKEY BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54576900, 54576999, '0109', 'ICBC TURKEY BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54577000, 54577099, '0109', 'ICBC TURKEY BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55863400, 55863499, '0109', 'ICBC TURKEY BANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 58941600, 58941699, '0109', 'ICBC TURKEY BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 90001700, 90001700, '0109', 'ICBC TURKEY BANK A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40070900, 40070999, '0111', 'FİNANS BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40107200, 40107299, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40227700, 40227799, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40227800, 40227899, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40256300, 40256399, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40308200, 40308299, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40638600, 40638699, '0111', 'FİNANS BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40936400, 40936499, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41014700, 41014799, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41438800, 41438899, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41556500, 41556599, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41595600, 41595699, '0111', 'FİNANS BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42009200, 42009299, '0111', 'FİNANS BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42237600, 42237699, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42731100, 42731199, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43137900, 43137999, '0111', 'FİNANS BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43565300, 43565399, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43975700, 43975799, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44100700, 44100799, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44239500, 44239599, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45933300, 45933399, '0111', 'FİNANS BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45683801, 45683801, '0111', 'FİNANS BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47967900, 47967999, '0111', 'FİNANS BANK A.Ş.', 'debit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49874900, 49874999, '0111', 'FİNANS BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49985000, 49985099, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49985100, 49985199, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49985200, 49985299, '0111', 'FİNANS BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49985300, 49985399, '0111', 'FİNANS BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51678900, 51678999, '0111', 'FİNANS BANK A.Ş.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51683500, 51683599, '0111', 'FİNANS BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51684300, 51684399, '0111', 'FİNANS BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51932400, 51932499, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52102200, 52102299, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52183600, 52183699, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52691100, 52691199, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52957200, 52957299, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53081800, 53081899, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53239407, 53239407, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53239423, 53239423, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53239476, 53239476, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53260718, 53260718, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53260737, 53260737, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53115700, 53115799, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53436100, 53436100, '0111', 'FİNANS BANK A.Ş.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53436199, 53436199, '0111', 'FİNANS BANK A.Ş.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53871300, 53871399, '0111', 'FİNANS BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53517700, 53517799, '0111', 'FİNANS BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53648012, 53648012, '0111', 'FİNANS BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53648027, 53648027, '0111', 'FİNANS BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53648089, 53648089, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53705800, 53705899, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53995700, 53995799, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54240400, 54240499, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54512000, 54512099, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54561600, 54561699, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54584700, 54584799, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54756700, 54756799, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54777200, 54777299, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54780000, 54780099, '0111', 'FİNANS BANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65878200, 65878201, '0111', 'FİNANS BANK A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 60105000, 60105099, '0111', 'FİNANS BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67723800, 67723899, '0111', 'FİNANS BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920200, 97920299, '0111', 'FİNANS BANK A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927900, 97927905, '0111', 'FİNANS BANK A.Ş.', 'debit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927902, 97927902, '0111', 'FİNANS BANK A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927903, 97927903, '0111', 'FİNANS BANK A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97920301, 97920301, '0111', 'FİNANS BANK A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53195600, 53195609, '0111', 'FİNANS BANK A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51548300, 51548399, '0111', 'FİNANS BANK A.Ş.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40591700, 40591799, '0123', 'HSBC BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40591800, 40591899, '0123', 'HSBC BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40591900, 40591999, '0123', 'HSBC BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40896900, 40896999, '0123', 'HSBC BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42490900, 42490999, '0123', 'HSBC BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42824000, 42824099, '0123', 'HSBC BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51000500, 51000599, '0123', 'HSBC BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52541300, 52541399, '0123', 'HSBC BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55047200, 55047299, '0123', 'HSBC BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55047300, 55047399, '0123', 'HSBC BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55214300, 55214399, '0123', 'HSBC BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53260468, 53260468, '0123', 'HSBC BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53260477, 53260477, '0123', 'HSBC BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55666500, 55666599, '0123', 'HSBC BANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67640100, 67640199, '0123', 'HSBC BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67719300, 67719399, '0123', 'HSBC BANK A.Ş.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 90001600, 90001600, '0123', 'HSBC BANK A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 36577000, 36577099, '0124', 'ALTERNATİF BANK A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 36577100, 36577199, '0124', 'ALTERNATİF BANK A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 36577200, 36577299, '0124', 'ALTERNATİF BANK A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 36577300, 36577399, '0124', 'ALTERNATİF BANK A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46628000, 46628099, '0124', 'ALTERNATİF BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46628200, 46628299, '0124', 'ALTERNATİF BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46628300, 46628399, '0124', 'ALTERNATİF BANK A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46628400, 46628499, '0124', 'ALTERNATİF BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51630800, 51630899, '0124', 'ALTERNATİF BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51645800, 51645899, '0124', 'ALTERNATİF BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52222100, 52222199, '0124', 'ALTERNATİF BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54483600, 54483699, '0124', 'ALTERNATİF BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55848500, 55848599, '0124', 'ALTERNATİF BANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65027100, 65027199, '0124', 'ALTERNATİF BANK A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65499700, 65499799, '0124', 'ALTERNATİF BANK A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67067000, 67067099, '0124', 'ALTERNATİF BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 9012501, 9012501, '0125', 'BURGAN BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53580600, 53580699, '0125', 'BURGAN BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40313400, 40313400, '0134', 'DENİZBANK A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40862500, 40862501, '0134', 'DENİZBANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40907000, 40907020, '0134', 'DENİZBANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42436000, 42436001, '0134', 'DENİZBANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42436100, 42436101, '0134', 'DENİZBANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46034600, 46034601, '0134', 'DENİZBANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46034700, 46034701, '0134', 'DENİZBANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47291400, 47291415, '0134', 'DENİZBANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47291500, 47291501, '0134', 'DENİZBANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41219905, 41219905, '0134', 'DENİZBANK A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47666200, 47666299, '0134', 'DENİZBANK A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48945600, 48945601, '0134', 'DENİZBANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48945800, 48945802, '0134', 'DENİZBANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 50812900, 50812999, '0134', 'DENİZBANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51006300, 51006302, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51011800, 51011802, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51011900, 51011901, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51201700, 51201701, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51211700, 51211701, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51492400, 51492403, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51673100, 51673199, '0134', 'DENİZBANK A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54228152, 54228152, '0134', 'DENİZBANK A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51674000, 51674099, '0134', 'DENİZBANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51674100, 51674199, '0134', 'DENİZBANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51691400, 51691499, '0134', 'DENİZBANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51704700, 51704799, '0134', 'DENİZBANK A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52001900, 52001999, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52030300, 52030303, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52351500, 52351599, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52954500, 52954599, '0134', 'DENİZBANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52987600, 52987699, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53333000, 53333099, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54342700, 54342799, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54676400, 54676499, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54983900, 54983999, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55267900, 55267999, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55557400, 55557400, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55563600, 55563699, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55566000, 55566099, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55844300, 55844399, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55844600, 55844699, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55844800, 55844899, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55846000, 55846099, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55851400, 55851499, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 60191200, 60191299, '0134', 'DENİZBANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67061000, 67061099, '0134', 'DENİZBANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65876103, 65876103, '0134', 'DENİZBANK A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65876201, 65876201, '0134', 'DENİZBANK A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65876500, 65876500, '0134', 'DENİZBANK A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97924300, 97924301, '0134', 'DENİZBANK A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46034500, 46034599, '0134', 'DENİZBANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65876100, 65876199, '0134', 'DENİZBANK A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65876200, 65876200, '0134', 'DENİZBANK A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65876601, 65876601, '0134', 'DENİZBANK A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54335800, 54335899, '0134', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42584600, 42584699, '0135', 'ANADOLUBANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42584700, 42584799, '0135', 'ANADOLUBANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42584800, 42584899, '0135', 'ANADOLUBANK A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42584900, 42584999, '0135', 'ANADOLUBANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44134100, 44134199, '0135', 'ANADOLUBANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52224000, 52224099, '0135', 'ANADOLUBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52224100, 52224199, '0135', 'ANADOLUBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53588100, 53588199, '0135', 'ANADOLUBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55430100, 55430199, '0135', 'ANADOLUBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55859300, 55859399, '0135', 'ANADOLUBANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55255700, 55255700, '0135', 'ANADOLUBANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 60307200, 60307299, '0135', 'ANADOLUBANK A.Ş.', 'debit', 'proprietary', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67646000, 67646099, '0135', 'ANADOLUBANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97924000, 97924099, '0135', 'ANADOLUBANK A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97925251, 97925252, '0135', 'ANADOLUBANK A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45314400, 45314499, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45314500, 45314599, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45314600, 45314699, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45314700, 45314799, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45314800, 45314899, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45314900, 45314900, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 50416600, 50416699, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'debit', 'proprietary', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51545600, 51545699, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51734300, 51734399, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51635700, 51635799, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53281300, 53281399, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53456300, 53456399, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53456500, 53456599, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53456700, 53456799, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53584300, 53584399, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55342700, 55342799, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 58187700, 58187799, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67112100, 67112199, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55988400, 55988499, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67115500, 67115599, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97921300, 97921399, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97924600, 97924699, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97924600, 97924699, '0143', 'AKTİF YATIRIM BANKASI A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46879100, 46879199, '0146', 'ODEA BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46879300, 46879399, '0146', 'ODEA BANK A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46879400, 46879499, '0146', 'ODEA BANK A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46879500, 46879599, '0146', 'ODEA BANK A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46879600, 46879699, '0146', 'ODEA BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46879700, 46879799, '0146', 'ODEA BANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46918000, 46918099, '0146', 'ODEA BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46918100, 46918199, '0146', 'ODEA BANK A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51694400, 51694499, '0146', 'ODEA BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51926100, 51926199, '0146', 'ODEA BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52234700, 52234799, '0146', 'ODEA BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52235600, 52235699, '0146', 'ODEA BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52236200, 52236299, '0146', 'ODEA BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52467700, 52467799, '0146', 'ODEA BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52695200, 52695299, '0146', 'ODEA BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52736900, 52736999, '0146', 'ODEA BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52738300, 52738399, '0146', 'ODEA BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52739600, 52739699, '0146', 'ODEA BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52806400, 52806499, '0146', 'ODEA BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53625500, 53625599, '0146', 'ODEA BANK A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54272400, 54272400, '0146', 'ODEA BANK A.Ş.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54503481, 54503481, '0146', 'ODEA BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67086800, 67086899, '0146', 'ODEA BANK A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97922000, 97922000, '0146', 'ODEA BANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97922001, 97922001, '0146', 'ODEA BANK A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 9015001, 9015001, '0150', 'Golden Global Yatırım Bankası A.Ş', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 9015002, 9015002, '0150', 'Golden Global Yatırım Bankası A.Ş', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 90000100, 90000100, '0150', 'Golden Global Yatırım Bankası A.Ş', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 90000101, 90000199, '0150', 'Golden Global Yatırım Bankası A.Ş', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47426300, 47426399, '0150', 'Golden Global Yatırım Bankası A.Ş', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54740200, 54740200, '0150', 'Golden Global Yatırım Bankası A.Ş', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97922100, 97922100, '0150', 'Golden Global Yatırım Bankası A.Ş', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97922103, 97922103, '0150', 'Golden Global Yatırım Bankası A.Ş', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47454000, 47454099, '0150', 'Golden Global Yatırım Bankası A.Ş', 'prepaid', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41771500, 41771599, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41771600, 41771699, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42300200, 42300299, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42493500, 42493599, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43228400, 43228499, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43228500, 43228599, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43452400, 43452499, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43457200, 43457299, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46335900, 46335999, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47967100, 47967199, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51158300, 51158399, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53379600, 53379699, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53397300, 53397399, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53426400, 53426499, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53618000, 53618099, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54723400, 54723499, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54823200, 54823299, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67739700, 67739799, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97924700, 97924704, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97924703, 97924799, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97922700, 97922704, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97922706, 97922708, '0203', 'ALBARAKA TÜRK KATILIM BANKASI A.Ş.', 'debit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40258900, 40258999, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40259000, 40259099, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40259100, 40259199, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40259200, 40259299, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40336000, 40336099, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43102400, 43102499, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43984700, 43984799, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43984800, 43984899, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'debit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43984900, 43984999, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48367300, 48367399, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48367400, 48367499, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51166000, 51166099, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51259500, 51259599, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51889600, 51889699, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52018000, 52018099, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52531200, 52531299, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52708300, 52708399, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52732700, 52732799, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52813300, 52813399, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53574800, 53574899, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54503489, 54503489, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53980300, 53980399, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54756400, 54756499, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55737000, 55737099, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927000, 97927000, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'debit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927001, 97927001, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97921600, 97921699, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97926700, 97926700, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97926750, 97926752, '0205', 'KUVEYT TÜRK KATILIM BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40074200, 40074299, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40495200, 40495299, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41168500, 41168599, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41627500, 41627599, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42492700, 42492799, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42846200, 42846299, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43562700, 43562799, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43562800, 43562899, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43562900, 43562999, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44120600, 44120699, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47095400, 47095499, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47991500, 47991599, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47991600, 47991699, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47991700, 47991799, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 48506100, 48506199, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49872400, 49872499, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49872500, 49872599, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51175800, 51175899, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51178300, 51178399, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51835800, 51835899, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52184800, 52184899, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52711155, 52711155, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52829300, 52829399, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53771900, 53771999, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54178600, 54178699, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54929400, 54929499, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55261000, 55261099, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 60604300, 60604399, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65875000, 65875003, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65875009, 65875009, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65875101, 65875104, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65875200, 65875200, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'debit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65875900, 65875900, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97921800, 97921899, '0206', 'TÜRKİYE FİNANS KATILIM BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52533900, 52533999, '0209', 'ZİRAAT KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52774900, 52774999, '0209', 'ZİRAAT KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53376486, 53376486, '0209', 'ZİRAAT KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53524800, 53524899, '0209', 'ZİRAAT KATILIM BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55784400, 55784499, '0209', 'ZİRAAT KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97925800, 97925801, '0209', 'ZİRAAT KATILIM BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65877600, 65877602, '0209', 'ZİRAAT KATILIM BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65877700, 65877700, '0209', 'ZİRAAT KATILIM BANKASI A.Ş.', 'credit', 'troy', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67058600, 67058699, '0209', 'ZİRAAT KATILIM BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 9021001, 9021001, '0210', 'VAKIF KATILIM BANKASI A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53535500, 53535500, '0210', 'VAKIF KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54798000, 54798000, '0210', 'VAKIF KATILIM BANKASI A.Ş.', 'credit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55821500, 55821500, '0210', 'VAKIF KATILIM BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65083600, 65083699, '0210', 'VAKIF KATILIM BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67054400, 67054400, '0210', 'VAKIF KATILIM BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67054450, 67054499, '0210', 'VAKIF KATILIM BANKASI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923000, 97923000, '0210', 'VAKIF KATILIM BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923050, 97923050, '0210', 'VAKIF KATILIM BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97925049, 97925099, '0210', 'VAKIF KATILIM BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97926500, 97926500, '0210', 'VAKIF KATILIM BANKASI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97926505, 97926505, '0210', 'VAKIF KATILIM BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97926506, 97926506, '0210', 'VAKIF KATILIM BANKASI A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97926100, 97926199, '0211', 'Türkiye Emlak Katılım Bankası A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97928700, 97928700, '0211', 'Türkiye Emlak Katılım Bankası A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927300, 97927300, '0825', 'BİRLEŞİK ÖDEME', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927303, 97927303, '0825', 'BİRLEŞİK ÖDEME', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52782300, 52782399, '0825', 'BİRLEŞİK ÖDEME', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52298900, 52298900, '0825', 'BİRLEŞİK ÖDEME', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52719200, 52719209, '0825', 'BİRLEŞİK ÖDEME', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52490747, 52490747, '0825', 'BİRLEŞİK ÖDEME', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52490708, 52490708, '0825', 'BİRLEŞİK ÖDEME', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52490775, 52490775, '0825', 'BİRLEŞİK ÖDEME', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49506604, 49506604, '0825', 'BİRLEŞİK ÖDEME', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45395501, 45395501, '0825', 'BİRLEŞİK ÖDEME', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51143600, 51143609, '0825', 'BİRLEŞİK ÖDEME', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41219900, 41219900, '0838', 'SİPAY', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41219907, 41219907, '0838', 'SİPAY', 'prepaid', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43461000, 43461099, '0838', 'SİPAY', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43461100, 43461199, '0838', 'SİPAY', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 42302500, 42302500, '0838', 'SİPAY', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53257220, 53257220, '0838', 'SİPAY', 'prepaid', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53257246, 53257246, '0838', 'SİPAY', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51965300, 51965399, '0838', 'SİPAY', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53257226, 53257226, '0838', 'SİPAY', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53257290, 53257290, '0838', 'SİPAY', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927102, 97927102, '0838', 'SİPAY', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927101, 97927101, '0838', 'SİPAY', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927100, 97927100, '0838', 'SİPAY', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927103, 97927103, '0838', 'SİPAY', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52958500, 52958599, '0838', 'SİPAY', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53257263, 53257263, '0838', 'SİPAY', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53257280, 53257280, '0838', 'SİPAY', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49859700, 49859799, '0839', 'OZAN ODEME', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52324300, 52324399, '0839', 'OZAN ODEME', 'prepaid', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53937500, 53937599, '0839', 'OZAN ODEME', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52711092, 52711092, '0839', 'OZAN ODEME', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45489401, 45489401, '0839', 'OZAN ODEME', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45489403, 45489403, '0839', 'OZAN ODEME', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97928100, 97928199, '0839', 'OZAN ODEME', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53580500, 53580599, '0864', 'IYZI ODEME VE ELEKTRONIK PARA HIZMETLERI A.Ş', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54503454, 54503454, '0864', 'IYZI ODEME VE ELEKTRONIK PARA HIZMETLERI A.Ş', 'prepaid', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53406000, 53406099, '0870', 'TT Ödeme ve Elektronik Para Hizmetleri A.Ş. ', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43957300, 43957399, '0890', 'FUPS', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43957500, 43957599, '0890', 'FUPS', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 40499000, 40499099, '0900', 'DENİZBANK A.Ş.', 'debit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51244600, 51244699, '0900', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51586500, 51586599, '0900', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52090900, 52090999, '0900', 'DENİZBANK A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43956200, 43956200, '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43956357, 43956357, '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47859300, 47859300, '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47859302, 47859302, '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47859305, 47859305, '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47859400, 47859400, '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53132500, 53132599, '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53561600, 53561699, '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53884100, 53884199, '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54241500, 54241599, '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', 'prepaid', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 55996400, 55996499, '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 65045700, 65045799, '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97924800, 97924899, '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97925700, 97925799, '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923500, 97923560, '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923575, 97923575, '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923599, 97923599, '6001', 'TÜRK ELEKTRONİK PARA A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41219911, 41219911, '6002', 'PAPARA ELEKTRONİK PARA HİZMETLERİ A.Ş', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41219913, 41219913, '6002', 'PAPARA ELEKTRONİK PARA HİZMETLERİ A.Ş', 'prepaid', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46095700, 46095799, '6002', 'PAPARA ELEKTRONİK PARA HİZMETLERİ A.Ş', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46095800, 46095899, '6002', 'PAPARA ELEKTRONİK PARA HİZMETLERİ A.Ş', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46095900, 46095999, '6002', 'PAPARA ELEKTRONİK PARA HİZMETLERİ A.Ş', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52979900, 52979999, '6002', 'PAPARA ELEKTRONİK PARA HİZMETLERİ A.Ş', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53123788, 53123788, '6002', 'PAPARA ELEKTRONİK PARA HİZMETLERİ A.Ş', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53138900, 53138999, '6002', 'PAPARA ELEKTRONİK PARA HİZMETLERİ A.Ş', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53592500, 53592599, '6002', 'PAPARA ELEKTRONİK PARA HİZMETLERİ A.Ş', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53937400, 53937499, '6002', 'PAPARA ELEKTRONİK PARA HİZMETLERİ A.Ş', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54879300, 54879399, '6002', 'PAPARA ELEKTRONİK PARA HİZMETLERİ A.Ş', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923970, 97923970, '6002', 'PAPARA ELEKTRONİK PARA HİZMETLERİ A.Ş', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43491361, 43491361, '6003', 'POSTA VE TELGRAF TEŞKİLATI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43491478, 43491478, '6003', 'POSTA VE TELGRAF TEŞKİLATI A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53320700, 53320799, '6003', 'POSTA VE TELGRAF TEŞKİLATI A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53669600, 53669699, '6003', 'POSTA VE TELGRAF TEŞKİLATI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53760800, 53760899, '6003', 'POSTA VE TELGRAF TEŞKİLATI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 67120000, 67120099, '6003', 'POSTA VE TELGRAF TEŞKİLATI A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97924900, 97924900, '6003', 'POSTA VE TELGRAF TEŞKİLATI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97925400, 97925400, '6003', 'POSTA VE TELGRAF TEŞKİLATI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97925900, 97925900, '6003', 'POSTA VE TELGRAF TEŞKİLATI A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927700, 97927709, '6003', 'POSTA VE TELGRAF TEŞKİLATI A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927800, 97927800, '6003', 'POSTA VE TELGRAF TEŞKİLATI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927810, 97927899, '6003', 'POSTA VE TELGRAF TEŞKİLATI A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43974800, 43974899, '6004', 'İNİNAL ÖDEME VE ELEKTRONİK PARA HİZMETLERİ AŞ.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46096200, 46096299, '6004', 'İNİNAL ÖDEME VE ELEKTRONİK PARA HİZMETLERİ AŞ.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 46336700, 46336799, '6004', 'İNİNAL ÖDEME VE ELEKTRONİK PARA HİZMETLERİ AŞ.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47394500, 47394599, '6004', 'İNİNAL ÖDEME VE ELEKTRONİK PARA HİZMETLERİ AŞ.', 'prepaid', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47850000, 47850099, '6004', 'İNİNAL ÖDEME VE ELEKTRONİK PARA HİZMETLERİ AŞ.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97926600, 97926600, '6004', 'İNİNAL ÖDEME VE ELEKTRONİK PARA HİZMETLERİ AŞ.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43472700, 43472799, '6005', 'TURKCELL ELEKTRONİK PARA VE ÖDEME HİZMETLERİ', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47168800, 47168899, '6005', 'TURKCELL ELEKTRONİK PARA VE ÖDEME HİZMETLERİ', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53543400, 53543499, '6005', 'TURKCELL ELEKTRONİK PARA VE ÖDEME HİZMETLERİ', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54503409, 54503409, '6005', 'TURKCELL ELEKTRONİK PARA VE ÖDEME HİZMETLERİ', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 49859800, 49859899, '6005', 'TURKCELL ELEKTRONİK PARA VE ÖDEME HİZMETLERİ', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923920, 97923920, '6005', 'TURKCELL ELEKTRONİK PARA VE ÖDEME HİZMETLERİ', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923922, 97923922, '6005', 'TURKCELL ELEKTRONİK PARA VE ÖDEME HİZMETLERİ', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923940, 97923940, '6005', 'TURKCELL ELEKTRONİK PARA VE ÖDEME HİZMETLERİ', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54504400, 54504499, '6005', 'TURKCELL ELEKTRONİK PARA VE ÖDEME HİZMETLERİ', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43968300, 43968399, '6006', 'PALADYUM ELEKTRONİK PARAVE ÖDEME HİZMETLERİ', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 43972400, 43972499, '6006', 'PALADYUM ELEKTRONİK PARAVE ÖDEME HİZMETLERİ', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97926000, 97926009, '6006', 'PALADYUM ELEKTRONİK PARAVE ÖDEME HİZMETLERİ', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97926607, 97926607, '6006', 'PALADYUM ELEKTRONİK PARAVE ÖDEME HİZMETLERİ', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927400, 97927400, '6006', 'PALADYUM ELEKTRONİK PARAVE ÖDEME HİZMETLERİ', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53097416, 53097416, '0091', 'ARAP TÜRK BANKASI AŞ.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53179006, 53179006, '0850', 'BPN Ödeme & E-Para Hizmetleri A.Ş. ', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 44111700, 44111703, '0911', 'AS Ödeme Hizmetleri ve Elektronik Para A.Ş.', 'prepaid', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923900, 97923900, '0911', 'AS Ödeme Hizmetleri ve Elektronik Para A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54187696, 54187696, '0213', 'T.O.M KATILIM BANKASI', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923910, 97923910, '0894', 'Ahlatcı Ödeme ve Elektronik Para Hizmetleri A.Ş', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 51410261, 51410261, '0833', 'Payporter Ödeme Hizmetleri ve Elektronik Para A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53839900, 53839999, '0912', 'Tom Pay Elektronik Para ve Ödeme Hizmetleri A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53839900, 53839999, '0912', 'Tom Pay Elektronik Para ve Ödeme Hizmetleri A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923960, 97923960, '0912', 'Tom Pay Elektronik Para ve Ödeme Hizmetleri A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923950, 97923950, '0846', 'Parolapara Elektronik Para ve Ödeme Hizmetleri A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54048634, 54048634, '0845', 'Vepara Elektronik Para ve Ödeme Hizmetleri A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 54262426, 54262426, '0914', 'Papel Elektronik Para ve Ödeme Hizmetleri A.Ş. ', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97922010, 97922010, '0212', 'Hayat Finans Katılım Bankası A.Ş', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52250300, 52250399, '0893', 'Dgpara Ödeme ve Elektronik Para Kuruluşu A.Ş.', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923930, 97923930, '0835', 'VODAFONE ELEKTRONİK PARA VE ÖDEME HİZMETLERİ A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 41219908, 41219908, '0835', 'VODAFONE ELEKTRONİK PARA VE ÖDEME HİZMETLERİ A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53034114, 53034114, '0828', 'Belbim Elektronik Para AŞ', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53034137, 53034137, '0828', 'Belbim Elektronik Para AŞ', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53034175, 53034175, '0828', 'Belbim Elektronik Para AŞ', 'prepaid', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923995, 97923995, '0842', 'Moneypay Ödeme ve Elektronik Para Hizmetleri A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97922715, 97922716, '0214', 'Dünya Katılım Bankası A.Ş.', 'debit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97922750, 97922750, '0214', 'Dünya Katılım Bankası A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 45489402, 45489402, '0157', 'Enpara Bank A.Ş.', 'credit', 'visa', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 47159900, 47159900, '0157', 'Enpara Bank A.Ş.', 'credit', 'visa', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 52936086, 52936086, '0157', 'Enpara Bank A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53241062, 53241062, '0157', 'Enpara Bank A.Ş.', 'debit', 'master_card', NULL, true, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53241068, 53241068, '0157', 'Enpara Bank A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53260733, 53260733, '0157', 'Enpara Bank A.Ş.', 'credit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 53648021, 53648021, '0157', 'Enpara Bank A.Ş.', 'debit', 'master_card', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 90003600, 90003600, '0157', 'Enpara Bank A.Ş.', 'credit', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97923990, 97923990, '0854', 'Vizyon Elektronik Para ve Ödeme Hizmetleri A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());
INSERT INTO bin_codes (id, bin_min, bin_max, bank_code, bank_name, card_type, card_association, card_brand, is_commercial, created_at, updated_at)
VALUES (gen_random_uuid(), 97927420, 97927421, '0849', 'Payco Elektronik Para ve Ödeme Hizmetleri A.Ş.', 'prepaid', 'troy', NULL, false, NOW(), NOW());

COMMIT;

-- Verify: SELECT COUNT(*) FROM banks; -- Expected: >= 62
-- Verify: SELECT COUNT(*) FROM bin_codes; -- Expected: 1135