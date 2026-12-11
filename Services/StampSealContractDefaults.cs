using ApartamentosRenta.Models;

namespace ApartamentosRenta.Services;

public static class StampSealContractDefaults
{
    public const string TitleEs = "Acuerdo de compra de estampillas y sellos";
    public const string SubtitleEs = "Documentación oficial · Estados Unidos";

    public const string TitleEn = "Stamp and seal purchase agreement";
    public const string SubtitleEn = "Official documentation · United States";

    public const string NoticeHtml = """
        <strong>Importante:</strong> Este acuerdo cubre la compra de <strong>estampillas</strong> y/o <strong>sellos</strong> oficiales
        requeridos para la documentación del alquiler de <strong>{{PropertyTitle}}</strong> en {{Address}}, {{City}}.
        Puedes seleccionar solo estampillas ({{StampsAmount}}), solo sellos ({{SealsAmount}}) o ambos ({{TotalAmount}}).
        """;

    public const string NoticeHtmlEn = """
        <strong>Important:</strong> This agreement covers the purchase of official <strong>stamps</strong> and/or <strong>seals</strong>
        required for rental documentation for <strong>{{PropertyTitle}}</strong> at {{Address}}, {{City}}.
        You may select stamps only ({{StampsAmount}}), seals only ({{SealsAmount}}), or both ({{TotalAmount}}).
        """;

    public const string BodyHtml = """
        <section class="contract-section">
            <h2>1. Objeto</h2>
            <p>
                El cliente (“Comprador”) acuerda comprar <span class="contract-dynamic-items-long">estampillas y sellos oficiales</span> a través de
                <strong>{{LandlordName}}</strong> para el expediente de alquiler de
                <strong>{{PropertyTitle}}</strong>, ubicado en <strong>{{Address}}, {{City}}</strong>.
            </p>
        </section>
        <section class="contract-section">
            <h2>2. Artículos y tarifas</h2>
            <ul>
                <li data-purchase-line="stamps">Paquete de estampillas oficiales: <strong>{{StampsAmount}}</strong></li>
                <li data-purchase-line="seals">Paquete de sellos oficiales: <strong>{{SealsAmount}}</strong></li>
                <li><strong>Total a pagar:</strong> <strong class="contract-dynamic-total">{{TotalAmount}}</strong></li>
            </ul>
            <p>Las tarifas cubren preparación, gestión y registro de la documentación de <span class="contract-dynamic-doc">estampilla y sello</span> requerida conforme a las normas estatales y locales de EE. UU.</p>
        </section>
        <section class="contract-section">
            <h2>3. Pago</h2>
            <ul>
                <li>Método de pago: Zelle a <strong>{{ZelleContact}}</strong> u otro método aprobado por escrito.</li>
                <li>El pago vence al firmar este acuerdo, salvo otro acuerdo.</li>
                <li>Referencia de alquiler mensual de esta unidad: {{MonthlyRent}} (las tarifas de estampillas/sellos son aparte del alquiler).</li>
            </ul>
        </section>
        <section class="contract-section">
            <h2>4. Entrega y uso</h2>
            <ul>
                <li><span class="contract-dynamic-items-cap">Estampillas y sellos</span> <span class="contract-dynamic-verb">son</span> emitidos solo para documentos relacionados con este alquiler.</li>
                <li>El Comprador no transferirá, revenderá ni hará mal uso de <span class="contract-dynamic-misuse">estampillas o sellos</span> oficiales.</li>
                <li>Plazo de procesamiento: normalmente 1–3 días hábiles tras confirmar el pago.</li>
            </ul>
        </section>
        <section class="contract-section">
            <h2>5. Reembolsos y cancelaciones</h2>
            <p>
                Una vez ordenadas o aplicadas las <span class="contract-dynamic-refund">estampillas o sellos</span> al expediente, las tarifas no son reembolsables excepto cuando la ley lo exija.
                Si la solicitud de alquiler se cancela antes de iniciar el proceso, puede aplicarse un reembolso parcial a discreción del Arrendador.
            </p>
        </section>
        <section class="contract-section">
            <h2>6. Reconocimiento</h2>
            <p>
                El Comprador confirma que las <span class="contract-dynamic-items">estampillas y sellos</span> son necesarios para cumplir con los requisitos locales de registro y formalización del arrendamiento,
                y acepta el monto total de <strong class="contract-dynamic-total">{{TotalAmount}}</strong>.
            </p>
        </section>
        """;

    public const string BodyHtmlEn = """
        <section class="contract-section">
            <h2>1. Purpose</h2>
            <p>
                The client (“Buyer”) agrees to purchase <span class="contract-dynamic-items-long">official stamps and seals</span> through
                <strong>{{LandlordName}}</strong> for the rental file of
                <strong>{{PropertyTitle}}</strong>, located at <strong>{{Address}}, {{City}}</strong>.
            </p>
        </section>
        <section class="contract-section">
            <h2>2. Items and fees</h2>
            <ul>
                <li data-purchase-line="stamps">Official stamps package: <strong>{{StampsAmount}}</strong></li>
                <li data-purchase-line="seals">Official seals package: <strong>{{SealsAmount}}</strong></li>
                <li><strong>Total due:</strong> <strong class="contract-dynamic-total">{{TotalAmount}}</strong></li>
            </ul>
            <p>Fees cover preparation, handling, and filing of <span class="contract-dynamic-doc">stamp and seal</span> documentation required under applicable U.S. state and local rules.</p>
        </section>
        <section class="contract-section">
            <h2>3. Payment</h2>
            <ul>
                <li>Payment method: Zelle to <strong>{{ZelleContact}}</strong> or another method approved in writing.</li>
                <li>Payment is due upon signing this agreement, unless otherwise agreed.</li>
                <li>Monthly rent reference for this unit: {{MonthlyRent}} (stamp/seal fees are separate from rent).</li>
            </ul>
        </section>
        <section class="contract-section">
            <h2>4. Delivery and use</h2>
            <ul>
                <li><span class="contract-dynamic-items-cap">Stamps and seals</span> <span class="contract-dynamic-verb">are</span> issued only for documents related to this rental.</li>
                <li>Buyer will not transfer, resell, or misuse official <span class="contract-dynamic-misuse">stamps or seals</span>.</li>
                <li>Processing time: normally 1–3 business days after payment is confirmed.</li>
            </ul>
        </section>
        <section class="contract-section">
            <h2>5. Refunds and cancellations</h2>
            <p>
                Once <span class="contract-dynamic-refund">stamps or seals</span> are ordered or applied to the file, fees are non-refundable except as required by law.
                If the rental application is canceled before processing begins, a partial refund may apply at Landlord’s discretion.
            </p>
        </section>
        <section class="contract-section">
            <h2>6. Acknowledgment</h2>
            <p>
                Buyer confirms that <span class="contract-dynamic-items">stamps and seals</span> are required to meet local registration and lease formalization requirements,
                and accepts the total amount of <strong class="contract-dynamic-total">{{TotalAmount}}</strong>.
            </p>
        </section>
        """;

    public static StampSealContract CreateForProperty(int propiedadId) => new()
    {
        PropiedadId = propiedadId,
        Title = TitleEs,
        Subtitle = SubtitleEs,
        NoticeHtml = NoticeHtml,
        BodyHtml = BodyHtml,
        UpdatedAt = DateTime.UtcNow
    };

    /// <summary>Public page content: English template when culture is EN; otherwise DB/Spanish defaults.</summary>
    public static (string Title, string Subtitle, string NoticeHtml, string BodyHtml) ResolveForPublic(StampSealContract? contract)
    {
        if (SiteCulture.IsEnglish)
        {
            return (TitleEn, SubtitleEn, NoticeHtmlEn, BodyHtmlEn);
        }

        var source = contract ?? CreateForProperty(0);
        return (source.Title, source.Subtitle, source.NoticeHtml, source.BodyHtml);
    }
}
