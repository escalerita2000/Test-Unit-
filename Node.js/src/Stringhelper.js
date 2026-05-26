class StringHelper {

truncate(text, maxLength, suffix = '...') {
    if (maxLength <= 0) {
        throw new Error('maxLength debe ser mayor que 0');
    }
    if (text.length <= maxLength) {
        return text;
    }
    return text.slice(0, maxLength) + suffix;
    }

    toSlug(text) {
        return text
            .toLowerCase()
            .replace(/\s+/g, '-')
            .replace(/[^a-z0-9-]/g, '')
            .replace(/-+/g, '-')        
            .replace(/^-|-$/g, '');    
    }

    countWords(text) {
        if (!text || !text.trim()) return 0;
    return text.trim().split(/\s+/).filter(Boolean).length;
    }
}

module.exports = StringHelper;