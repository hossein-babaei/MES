const DateTimePickerType = {
    'time': 0,
    'nullableTime': 1,
    'date': 2,
    'nullableDate': 3,
    'datetime': 4,
    'nullableDatetime': 5
};
Object.freeze(DateTimePickerType);

const InlineEditDataType = {
    'text': 0,
    'bool': 1,
    'enum': 2,
    'date': 3,
    'number': 4
}
Object.freeze(InlineEditDataType);

const SortType = {
    'asc': 0,
    'desc': 1
}
Object.freeze(SortType);

const SystemModelPropertyRelationType = {
    'none': 0,
    'one': 1,
    'many': 2
}
Object.freeze(SystemModelPropertyRelationType);

const MongoSearchTemplateType = {
    'full': 0,
    'partial': 1
}
Object.freeze(MongoSearchTemplateType);