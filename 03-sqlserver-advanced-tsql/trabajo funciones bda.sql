--1. Funci�n para calcular el promedio de un conjunto de valores:
--revisar
CREATE FUNCTION CalcularPromedio
(
    @Valores NVARCHAR(MAX)
)
RETURNS DECIMAL(10, 2)
AS
BEGIN
    DECLARE @Suma DECIMAL(10, 2)
    DECLARE @Contador INT
    SET @Suma = 0
    SET @Contador = 0

    DECLARE @Valor DECIMAL(10, 2)
    DECLARE @CsvCursor CURSOR

    SET @CsvCursor = CURSOR FOR
    SELECT CONVERT(DECIMAL(10, 2), Value) FROM STRING_SPLIT(@Valores, ',')

    OPEN @CsvCursor

    FETCH NEXT FROM @CsvCursor INTO @Valor

    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @Suma = @Suma + @Valor
        SET @Contador = @Contador + 1
        FETCH NEXT FROM @CsvCursor INTO @Valor
    END

    CLOSE @CsvCursor
    DEALLOCATE @CsvCursor

    IF @Contador > 0
    BEGIN
        RETURN @Suma / @Contador
    END
    ELSE
    BEGIN
        RETURN NULL
    END
END


--Esta funci�n toma una cadena de valores separados por comas, calcula su promedio y lo devuelve.

--2. Funci�n para calcular el factorial de un n�mero:

--este da
CREATE FUNCTION CalcularFactorial
(
    @Numero INT
)
RETURNS BIGINT
AS
BEGIN
    DECLARE @Resultado BIGINT
    SET @Resultado = 1

    WHILE @Numero > 1
    BEGIN
        SET @Resultado = @Resultado * @Numero
        SET @Numero = @Numero - 1
    END

    RETURN @Resultado
END


--Esta funci�n toma un n�mero entero y calcula su factorial.

--3. Funci�n para calcular el inter�s compuesto:

--este da
CREATE FUNCTION CalcularInteresCompuesto
(
    @CapitalInicial DECIMAL(10, 2),
    @TasaInteres DECIMAL(10, 2),
    @Periodos INT
)
RETURNS DECIMAL(10, 2)
AS
BEGIN
    DECLARE @Resultado DECIMAL(10, 2)
    SET @Resultado = @CapitalInicial * POWER((1 + @TasaInteres), @Periodos)
    RETURN @Resultado
END


--4. Funci�n para calcular la ra�z cuadrada de un n�mero:

--este da
CREATE FUNCTION CalcularRaizCuadrada
(
    @Numero DECIMAL(10, 2)
)
RETURNS DECIMAL(10, 2)
AS
BEGIN
    DECLARE @Resultado DECIMAL(10, 2)
    SET @Resultado = SQRT(@Numero)
    RETURN @Resultado
END


--Esta funci�n toma un n�mero y devuelve su ra�z cuadrada.

--5. Funci�n para calcular el logaritmo natural de un n�mero:

este da
CREATE FUNCTION CalcularLogaritmoNatural
(
    @Numero DECIMAL(10, 2)
)
RETURNS DECIMAL(10, 2)
AS
BEGIN
    DECLARE @Resultado DECIMAL(10, 2)
    SET @Resultado = LOG(@Numero)
    RETURN @Resultado
END



