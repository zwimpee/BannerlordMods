<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:output omit-xml-declaration="yes"/>
	<xsl:template match="@*|node()">
		<xsl:copy>
			<xsl:apply-templates select="@*|node()"/>
		</xsl:copy>
	</xsl:template>

	<!--
		VANILLA TROOPS: Preserved for now.
		Our LOTR cultures reference LOTR troop IDs (gondor_levyman, rohan_wold_recruit, etc.)
		Vanilla troops (vlandian_recruit, imperial_recruit, etc.) survive in memory but
		are not referenced by any LOTR culture. They are harmless dead weight.

		We will add surgical strips later once the mod is stable and we can verify
		each strip has a matching replacement.
	-->

</xsl:stylesheet>
